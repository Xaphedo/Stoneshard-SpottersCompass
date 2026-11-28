using System;
using System.Collections.Generic;
using StoneForge;
using SpottersCompass.Config;
using SpottersCompass.Core;
using SpottersCompass.Localization;

[assembly: HookScript(nameof(Scripts.scr_stateAttack))]
[assembly: HookScript(nameof(Scripts.scr_random_speech))]
[assembly: HookScript(nameof(Scripts.scr_voice_text))]
[assembly: HookScript(nameof(Scripts.scr_actionsLogSpeech))]

namespace SpottersCompass.Hooks;

internal sealed class InterruptionSpeechHook
{
    private const double FollowUpDelaySeconds = 1.6;
    private const int DefaultSpeechColor = 16777215;
    private const int DefaultSpeechOffsetY = -39;

    private sealed class ActiveInterruption
    {
        public ActiveInterruption(string tag, string directionBark, InterruptionBarkMode mode)
        {
            Tag = tag;
            DirectionBark = directionBark;
            Mode = mode;
        }

        public string Tag { get; }
        public string DirectionBark { get; }
        public InterruptionBarkMode Mode { get; }
        public bool IsGenericInterruption => string.Equals(Tag, VanillaSymbols.SpeechTagGenericInterruption, StringComparison.Ordinal);
        public string? RenderedBark { get; set; }
    }

    private sealed class PendingFollowUp
    {
        public PendingFollowUp(
            Instance player,
            Instance precedingText,
            string regularBark,
            string speechTag,
            GmValue color,
            GmValue offsetX,
            GmValue offsetY,
            int room,
            double remainingSeconds)
        {
            Player = player;
            PrecedingText = precedingText;
            RegularBark = regularBark;
            SpeechTag = speechTag;
            Color = color;
            OffsetX = offsetX;
            OffsetY = offsetY;
            Room = room;
            RemainingSeconds = remainingSeconds;
        }

        public Instance Player { get; }
        public Instance PrecedingText { get; }
        public string RegularBark { get; }
        public string SpeechTag { get; }
        public GmValue Color { get; }
        public GmValue OffsetX { get; }
        public GmValue OffsetY { get; }
        public int Room { get; }
        public double RemainingSeconds { get; set; }
        public bool ShouldLog { get; set; }
        public Instance LogSpeaker { get; set; }
        public string? LogTag { get; set; }
    }

    private readonly ModContext _context;
    private readonly ModConfig _config;
    private readonly CompassLocalizer _localizer;
    private readonly Stack<Instance> _attackingEnemyStack = new();
    private ActiveInterruption? _active;
    private PendingFollowUp? _pendingFollowUp;
    private bool _emittingFollowUp;

    public InterruptionSpeechHook(ModContext context, ModConfig config, CompassLocalizer localizer)
    {
        _context = context;
        _config = config;
        _localizer = localizer;

        Scripts.scr_stateAttack.Before(context, OnStateAttackBefore);
        Scripts.scr_stateAttack.After(context, OnStateAttackAfter);
        Scripts.scr_random_speech.Before(context, OnRandomSpeechBefore);
        Scripts.scr_random_speech.After(context, OnRandomSpeechAfter);
        Scripts.scr_voice_text.Before(context, OnVoiceTextBefore);
        Scripts.scr_actionsLogSpeech.Before(context, OnActionsLogSpeechBefore);
    }

    public void Reset()
    {
        _attackingEnemyStack.Clear();
        _active = null;
        _pendingFollowUp = null;
        _emittingFollowUp = false;
    }

    public void Tick(double deltaTime)
    {
        PendingFollowUp? pending = _pendingFollowUp;
        if (pending == null)
            return;

        if (!Game.Running || !Gm.InGame || !Player.Exists || Gm.Room != pending.Room || pending.Player.IsGone)
        {
            _pendingFollowUp = null;
            return;
        }

        if (_config.BarkMode != InterruptionBarkMode.SeparatePreceding
            || Game.Global[VanillaSymbols.GlobalVoiceOff].AsBool
            || Game.CallScript(VanillaSymbols.ScriptIsCutscene, pending.Player).AsBool)
        {
            _pendingFollowUp = null;
            return;
        }

        if (HasNewerPlayerBark(pending.Player, pending.PrecedingText))
        {
            _pendingFollowUp = null;
            return;
        }

        pending.RemainingSeconds -= Math.Max(0.0, deltaTime);
        bool precedingGone = !pending.PrecedingText.IsNone && pending.PrecedingText.IsGone;
        if (pending.RemainingSeconds > 0.0 && !precedingGone)
            return;

        _pendingFollowUp = null;
        EmitFollowUp(pending);
    }

    private bool OnStateAttackBefore(ScriptCall call)
    {
        Instance enemy = call.Self.IsNone ? default : call.Self.Persist();
        _attackingEnemyStack.Push(enemy);
        return false;
    }

    private void OnStateAttackAfter(ScriptCall call)
    {
        if (_attackingEnemyStack.Count > 0)
            _attackingEnemyStack.Pop();
    }

    private bool OnRandomSpeechBefore(ScriptCall call)
    {
        _active = null;
        if (_emittingFollowUp || _attackingEnemyStack.Count == 0)
            return false;

        InterruptionBarkMode mode = _config.BarkMode;
        if (mode == InterruptionBarkMode.Disabled)
            return false;

        if (call.Args.Length < 3 || call.Args[0].Kind != GmKind.String)
            return false;

        string tag = call.Args[0].AsString;
        if (tag.Length == 0 || !IsPlayerTarget(call.Args[2]))
            return false;

        CardinalDirection direction = InstanceDirectionHelper.GetDirectionFromPlayer(_attackingEnemyStack.Peek());
        if (direction == CardinalDirection.Unknown)
            return false;

        string? directionBark = _localizer.GetInterruptionBark(direction);
        if (string.IsNullOrEmpty(directionBark))
            return false;

        _active = new ActiveInterruption(tag, directionBark, mode);
        return false;
    }

    private void OnRandomSpeechAfter(ScriptCall call)
    {
        _active = null;
    }

    private bool OnVoiceTextBefore(ScriptCall call)
    {
        if (_emittingFollowUp || _active == null)
            return false;

        if (call.Args.Length < 1 || call.Args[0].Kind != GmKind.String)
            return false;

        string regularBark = call.Args[0].AsString;
        if (regularBark.Length == 0)
            return false;

        // A new interruption supersedes any queued follow-up from an earlier one.
        _pendingFollowUp = null;

        if (_active.Mode == InterruptionBarkMode.Replace || _active.IsGenericInterruption)
        {
            _active.RenderedBark = _active.DirectionBark;
            call.Args[0] = _active.DirectionBark;
            call.Result = Scripts.scr_voice_text.CallOriginal(call);
            return true;
        }

        if (_active.Mode == InterruptionBarkMode.SameLine)
        {
            string combined = _localizer.CombineSameLine(_active.DirectionBark, regularBark);
            _active.RenderedBark = combined;
            call.Args[0] = combined;
            call.Result = Scripts.scr_voice_text.CallOriginal(call);
            return true;
        }

        // SeparatePreceding: show the directional bark first, then emit the regular vanilla bark after a short beat.
        _active.RenderedBark = _active.DirectionBark;
        call.Args[0] = _active.DirectionBark;
        GmValue created = Scripts.scr_voice_text.CallOriginal(call);
        call.Result = created;

        Instance player = Player.Instance;
        if (!player.IsNone && player.Exists)
        {
            _pendingFollowUp = new PendingFollowUp(
                player.Persist(),
                Instance.Of(created),
                regularBark,
                _active.Tag,
                call.Args.Length > 2 ? call.Args[2] : DefaultSpeechColor,
                call.Args.Length > 3 ? call.Args[3] : 0,
                call.Args.Length > 4 ? call.Args[4] : DefaultSpeechOffsetY,
                Gm.Room,
                FollowUpDelaySeconds);
        }

        return true;
    }

    private bool OnActionsLogSpeechBefore(ScriptCall call)
    {
        if (_emittingFollowUp || _active == null || _active.RenderedBark == null)
            return false;

        if (call.Args.Length < 3)
            return false;

        if (_active.Mode == InterruptionBarkMode.SeparatePreceding
            && !_active.IsGenericInterruption
            && _pendingFollowUp != null)
        {
            _pendingFollowUp.ShouldLog = true;
            _pendingFollowUp.LogSpeaker = Instance.Of(call.Args[0]);
            _pendingFollowUp.LogTag = call.Args[1].AsString;
        }

        call.Args[2] = _active.RenderedBark;
        call.Result = Scripts.scr_actionsLogSpeech.CallOriginal(call);
        return true;
    }

    private void EmitFollowUp(PendingFollowUp pending)
    {
        if (!pending.Player.Exists)
            return;

        GmValue canSpeak = pending.Player.Get(VanillaSymbols.VarCanSpeak);
        if (!canSpeak.IsUndefined && !canSpeak.AsBool)
            return;

        _emittingFollowUp = true;
        try
        {
            Game.CallScript(
                VanillaSymbols.ScriptVoiceText,
                pending.Player,
                pending.RegularBark,
                -4,
                pending.Color,
                pending.OffsetX,
                pending.OffsetY,
                0);

            if (pending.ShouldLog && Game.CallScript(VanillaSymbols.ScriptActionsLogVisible, pending.Player, pending.Player).AsBool)
            {
                Instance speaker = !pending.LogSpeaker.IsNone && pending.LogSpeaker.Exists
                    ? pending.LogSpeaker
                    : pending.Player;
                string tag = string.IsNullOrEmpty(pending.LogTag) ? pending.SpeechTag : pending.LogTag;
                Game.CallScript(VanillaSymbols.ScriptActionsLogSpeech, default, speaker, tag, pending.RegularBark);
            }
        }
        catch (Exception e)
        {
            _context.Log($"Failed to emit follow-up interruption bark: {e.Message}");
        }
        finally
        {
            _emittingFollowUp = false;
        }
    }

    private static bool IsPlayerTarget(GmValue value)
    {
        if (value.Kind == GmKind.Real && value.AsInt == (int)GameObjectId.o_player)
            return true;

        return Units.IsPlayer(value);
    }

    private static bool HasNewerPlayerBark(Instance player, Instance expectedText)
    {
        if (expectedText.IsNone)
            return false;

        foreach (Instance text in Instances.All(GameObjectId.o_unit_text))
        {
            if (!text.Exists)
                continue;

            Instance owner = Instance.Of(text.Get(VanillaSymbols.VarOwner));
            if (owner.Equals(player) && !text.Equals(expectedText))
                return true;
        }

        return false;
    }
}
