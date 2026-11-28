using StoneForge;
using SpottersCompass.Localization;

namespace SpottersCompass.Config;

public enum InterruptionBarkMode
{
    SameLine = 0,
    SeparatePreceding = 1,
    Replace = 2,
    Disabled = 3,
}

public sealed class ModConfig
{
    private readonly ChoiceSetting _barkMode;
    private readonly ChoiceSetting _logMode;

    public ModConfig(ModSettings settings, CompassLocalizer localizer)
    {
        _barkMode = settings.Choice(
            ModConstants.SettingBarkMode,
            localizer.Get(ModConstants.LocSettingBarkLabel),
            new[]
            {
                localizer.Get(ModConstants.LocSettingBarkSameLine),
                localizer.Get(ModConstants.LocSettingBarkSeparate),
                localizer.Get(ModConstants.LocSettingBarkReplace),
                localizer.Get(ModConstants.LocSettingDisabled),
            },
            defaultIndex: (int)InterruptionBarkMode.SameLine,
            tooltip: localizer.Get(ModConstants.LocSettingBarkTooltip));

        _logMode = settings.Choice(
            ModConstants.SettingLogMode,
            localizer.Get(ModConstants.LocSettingLogLabel),
            new[]
            {
                localizer.Get(ModConstants.LocSettingEnabled),
                localizer.Get(ModConstants.LocSettingDisabled),
            },
            defaultIndex: 0,
            tooltip: localizer.Get(ModConstants.LocSettingLogTooltip));
    }

    public InterruptionBarkMode BarkMode => _barkMode.Value switch
    {
        1 => InterruptionBarkMode.SeparatePreceding,
        2 => InterruptionBarkMode.Replace,
        3 => InterruptionBarkMode.Disabled,
        _ => InterruptionBarkMode.SameLine,
    };

    public bool SpottedLogEnabled => _logMode.Value == 0;
}
