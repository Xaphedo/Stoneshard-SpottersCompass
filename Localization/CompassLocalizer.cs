using System;
using StoneForge;
using SpottersCompass.Core;

namespace SpottersCompass.Localization;

public sealed class CompassLocalizer
{
    private readonly ModLocalization _localization;
    private readonly Action<string> _log;

    public CompassLocalizer(ModContext context)
    {
        _localization = context.Localization;
        _log = context.Log;
    }

    public string Get(string key, params object?[] arguments) => _localization.Get(key, arguments);

    public string? GetSpottedLogPattern(CardinalDirection direction)
    {
        string suffix = CompassMath.ToKeySuffix(direction);
        if (suffix.Length == 0)
            return null;

        string key = ModConstants.LocSpottedLogPrefix + suffix;
        string pattern = _localization.Get(key, VanillaSymbols.LogPlaceholderFirst);
        return string.Equals(pattern, key, StringComparison.Ordinal) ? null : pattern;
    }

    public string? GetInterruptionBark(CardinalDirection direction)
    {
        string suffix = CompassMath.ToKeySuffix(direction);
        if (suffix.Length == 0)
            return null;

        string key = ModConstants.LocInterruptionPrefix + suffix;
        string raw = _localization.Get(key);
        if (string.Equals(raw, key, StringComparison.Ordinal))
            return null;

        return ResolveGender(raw);
    }

    public string CombineSameLine(string directionBark, string regularBark)
    {
        string combined = _localization.Get(ModConstants.LocBarkCombine, directionBark, regularBark);
        if (string.Equals(combined, ModConstants.LocBarkCombine, StringComparison.Ordinal))
            return directionBark + " " + regularBark;

        return combined;
    }

    private string ResolveGender(string text)
    {
        if (!text.Contains(" / ", StringComparison.Ordinal) && !text.Contains('['))
            return text;

        try
        {
            GmValue resolved = Game.CallScript(VanillaSymbols.ScriptDialogTextChooseGender, default, text);
            if (resolved.Kind == GmKind.String && resolved.AsString.Length > 0)
                return resolved.AsString;
        }
        catch (Exception e)
        {
            _log($"Gender resolution failed for \"{text}\": {e.Message}");
        }

        int sep = text.IndexOf(" / ", StringComparison.Ordinal);
        return sep >= 0 ? text.Substring(0, sep) : text;
    }
}
