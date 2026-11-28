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
}

/// <summary>
/// Vanilla Stoneshard symbol names verified against references/vanilla_gml/CodeEntries/.
/// </summary>
public static class VanillaSymbols
{
    // Scripts
    public const string ScriptEnemyFogVisibleUpdate = "scr_enemy_fog_visible_update";
    public const string ScriptActionsLog = "scr_actionsLog";
    public const string ScriptActionsLogGetPattern = "scr_actionsLogGetPattern";
    public const string ScriptActionsLogVisible = "scr_actionsLogVisible";
    public const string ScriptActionsLogSpeech = "scr_actionsLogSpeech";
    public const string ScriptStateAttack = "scr_stateAttack";
    public const string ScriptRandomSpeech = "scr_random_speech";
    public const string ScriptVoiceText = "scr_voice_text";
    public const string ScriptDialogTextChooseGender = "scr_dialog_text_choose_gender";
    public const string ScriptIsCutscene = "scr_is_cutscene";

    // Log and speech keys
    public const string LogKeyEnemyFov = "enemyFOV";
    public const string SpeechTagGenericInterruption = "interruption";
    public const string LogPlaceholderFirst = "$1";

    // Instance variables
    public const string VarGridX = "grid_x";
    public const string VarGridY = "grid_y";
    public const string VarX = "x";
    public const string VarY = "y";
    public const string VarOwner = "owner";
    public const string VarCanSpeak = "can_speak";

    // Global variables
    public const string GlobalVoiceOff = "voice_off";
}
