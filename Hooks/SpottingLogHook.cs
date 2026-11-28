using System;
using System.Collections.Generic;
using StoneForge;
using SpottersCompass.Config;
using SpottersCompass.Core;
using SpottersCompass.Localization;

[assembly: HookScript(nameof(Scripts.scr_enemy_fog_visible_update))]
[assembly: HookScript(nameof(Scripts.scr_actionsLog))]
[assembly: HookScript(nameof(Scripts.scr_actionsLogGetPattern))]

namespace SpottersCompass.Hooks;

internal sealed class SpottingLogHook
{
    private readonly ModConfig _config;
    private readonly CompassLocalizer _localizer;
    private readonly Stack<Instance> _spottingStack = new();
    private string? _pendingSpottedPattern;

    public SpottingLogHook(ModContext context, ModConfig config, CompassLocalizer localizer)
    {
        _config = config;
        _localizer = localizer;

        Scripts.scr_enemy_fog_visible_update.Before(context, OnFogVisibleBefore);
        Scripts.scr_enemy_fog_visible_update.After(context, OnFogVisibleAfter);
        Scripts.scr_actionsLog.Before(context, OnActionsLogBefore);
        Scripts.scr_actionsLog.After(context, OnActionsLogAfter);
        Scripts.scr_actionsLogGetPattern.Before(context, OnActionsLogGetPatternBefore);
    }

    public void Reset()
    {
        _spottingStack.Clear();
        _pendingSpottedPattern = null;
    }

    private bool OnFogVisibleBefore(ScriptCall call)
    {
        Instance enemy = call.Args.Length > 0 ? Instance.Of(call.Args[0]) : default;
        _spottingStack.Push(enemy);
        return false;
    }

    private void OnFogVisibleAfter(ScriptCall call)
    {
        if (_spottingStack.Count > 0)
            _spottingStack.Pop();
        _pendingSpottedPattern = null;
    }

    private bool OnActionsLogBefore(ScriptCall call)
    {
        _pendingSpottedPattern = null;
        if (!_config.SpottedLogEnabled || _spottingStack.Count == 0)
            return false;

        if (call.Args.Length < 1 || call.Args[0].Kind != GmKind.String)
            return false;

        if (!string.Equals(call.Args[0].AsString, VanillaSymbols.LogKeyEnemyFov, StringComparison.Ordinal))
            return false;

        CardinalDirection direction = InstanceDirectionHelper.GetDirectionFromPlayer(_spottingStack.Peek());
        if (direction == CardinalDirection.Unknown)
            return false;

        _pendingSpottedPattern = _localizer.GetSpottedLogPattern(direction);
        return false;
    }

    private void OnActionsLogAfter(ScriptCall call)
    {
        _pendingSpottedPattern = null;
    }

    private bool OnActionsLogGetPatternBefore(ScriptCall call)
    {
        if (_pendingSpottedPattern == null)
            return false;

        if (call.Args.Length < 1 || call.Args[0].Kind != GmKind.String)
            return false;

        if (!string.Equals(call.Args[0].AsString, VanillaSymbols.LogKeyEnemyFov, StringComparison.Ordinal))
            return false;

        call.Result = _pendingSpottedPattern;
        _pendingSpottedPattern = null;
        return true;
    }
}
