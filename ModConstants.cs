#nullable enable
namespace SpottersCompass;

public static class ModConstants
{
    public const string ModTag = "SpCo";
    public const string ModTagLower = "spco";

    public const string SettingBarkMode = "spco_barkMode";
    public const string SettingLogMode = "spco_logMode";

    public const string LocSettingBarkLabel = "spco_setting_bark_label";
    public const string LocSettingBarkTooltip = "spco_setting_bark_tooltip";
    public const string LocSettingBarkSameLine = "spco_setting_bark_same_line";
    public const string LocSettingBarkSeparate = "spco_setting_bark_separate";
    public const string LocSettingBarkReplace = "spco_setting_bark_replace";
    public const string LocSettingLogLabel = "spco_setting_log_label";
    public const string LocSettingLogTooltip = "spco_setting_log_tooltip";
    public const string LocSettingEnabled = "spco_setting_enabled";
    public const string LocSettingDisabled = "spco_setting_disabled";

    public const string LocBarkCombine = "spco_bark_combine";
    public const string LocSpottedLogPrefix = "spco_log_spotted_";
    public const string LocInterruptionPrefix = "spco_interruption_";

    public static readonly string[] DirectionSuffixes =
    {
        "East",
        "NorthEast",
        "North",
        "NorthWest",
        "West",
        "SouthWest",
        "South",
        "SouthEast",
    };

    // Stoneshard table column order verified verbatim against table_log and table_gui:
    // id;Русский;English;中文;Deutsch;Español (LATAM);Français;Italiano;Português;Polski;Türkçe;日本語;한국어;
    public static readonly string[] StoneshardLocaleOrder =
    {
        "ru-RU",
        "en-US",
        "zh-CN",
        "de-DE",
        "es-419",
        "fr-FR",
        "it-IT",
        "pt-BR",
        "pl-PL",
        "tr-TR",
        "ja-JP",
        "ko-KR",
    };

    public const int ExpectedTableColumns = 13; // id + 12 languages, with trailing ';'
}

public static class VanillaSymbols
{
    public const string TableLog = "gml_GlobalScript_table_log";
    public const string TableGui = "gml_GlobalScript_table_gui";

    public const string ScriptEnemyFogVisibleUpdate = "gml_GlobalScript_scr_enemy_fog_visible_update";
    public const string ScriptStateAttack = "gml_GlobalScript_scr_stateAttack";
    public const string ScriptRandomSpeech = "gml_GlobalScript_scr_random_speech";

    public const string ObjectDataLoaderOther10 = "gml_Object_o_dataLoader_Other_10";
    public const string ObjectSettingsTabOther10 = "gml_Object_o_settings_tab_Other_10";
    public const string ObjectSettingsTabOther11 = "gml_Object_o_settings_tab_Other_11";

    public const string TableTextEndMarker = ";text_end;";
}
