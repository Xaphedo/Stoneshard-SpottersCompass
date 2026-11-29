#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using ModShardLauncher;
using ModShardLauncher.Mods;
using SpottersCompass.Config;
using UndertaleModLib.Models;

namespace SpottersCompass;

public class SpottersCompass : Mod
{
    public override string Author => "Xaphedo";
    public override string Name => "Spotter's Compass";
    public override string Description => "Adds cardinal directions to enemy spotted logs and combat interruption barks.";
    public override string ShortDesc => "Adds cardinal directions to spotted logs and interruption barks.";
    public override string Version => "2.0.0.0";
    public override string TargetVersion => "0.9.3.14";

    public override void PatchMod()
    {
        string? overrideDir = ResolveOverrideDirectory();
        PatchConfig config = PatchConfig.Load(overrideDir);
        LocalizationBundle localization = LocalizationBundle.Load(overrideDir);

        // 1. Inject localized spotted log patterns into table_log and UI/interruption strings into table_gui.
        PatchLocalizationTables(localization);

        // 2. Register custom objects before functions that reference them.
        UndertaleGameObject controllerObj = RegisterCustomObjects();

        // 3. Inject SpCo-tagged GML functions (one function per .gml file, clean MSL-safe syntax).
        RegisterGmlFunctions(config);

        // 4. Attach events that call SpCo scripts now that all scr_spco_* functions are registered.
        Msl.AddNewEvent(controllerObj, ModFiles.GetCode("o_spco_controller_Step_0.gml"), EventType.Step, 0);
        Msl.AddNewEvent("o_combobox_spco_barkMode", ModFiles.GetCode("o_combobox_spco_barkMode_Other_11.gml"), EventType.Other, 11);
        Msl.AddNewEvent("o_checkbox_spco_logMode", ModFiles.GetCode("o_combobox_spco_logMode_Other_11.gml"), EventType.Other, 11);

        // 5. Patch vanilla hooks cleanly via Msl.LoadGML + verified MatchFrom anchors (zero raw assembly iterators).
        PatchVanillaHooks();
    }

    private string? ResolveOverrideDirectory()
    {
        // Optional patch-time override folder next to the .sml (e.g. Mods/SpottersCompass/)
        if (ModFiles != null && !string.IsNullOrEmpty(ModFiles.Path))
        {
            string? modDir = Path.GetDirectoryName(ModFiles.Path);
            if (!string.IsNullOrEmpty(modDir))
            {
                string sidecarDir = Path.Combine(modDir, "SpottersCompass");
                if (Directory.Exists(sidecarDir))
                    return sidecarDir;
            }
        }

        // Fall back to ModSources/SpottersCompass when patching locally during development.
        if (!string.IsNullOrEmpty(ModLoader.ModSourcesPath))
        {
            string sourceDir = Path.Combine(ModLoader.ModSourcesPath, "SpottersCompass");
            if (Directory.Exists(sourceDir))
                return sourceDir;
        }

        return null;
    }

    private static void PatchLocalizationTables(LocalizationBundle localization)
    {
        // table_log: 13 columns (id + 12 languages, trailing ';'), text section ends at ";text_end;..."
        var logRows = new List<string>(ModConstants.DirectionSuffixes.Length);
        foreach (string suffix in ModConstants.DirectionSuffixes)
        {
            string key = ModConstants.LocSpottedLogPrefix + suffix;
            // Convert C# "{0}" placeholder to Stoneshard's "$1" actionsLog placeholder.
            logRows.Add(localization.BuildTableRow(key, val => val.Replace("{0}", "$1")));
        }
        InjectIntoTextSection(VanillaSymbols.TableLog, logRows);

        // table_gui: 13 columns (id + 12 languages, trailing ';'), text section ends at ";text_end;..."
        var guiKeys = new List<string>
        {
            ModConstants.LocBarkCombine,
            ModConstants.LocSettingBarkLabel,
            ModConstants.LocSettingBarkTooltip,
            ModConstants.LocSettingBarkSameLine,
            ModConstants.LocSettingBarkSeparate,
            ModConstants.LocSettingBarkReplace,
            ModConstants.LocSettingLogLabel,
            ModConstants.LocSettingLogTooltip,
            ModConstants.LocSettingEnabled,
            ModConstants.LocSettingDisabled,
        };
        foreach (string suffix in ModConstants.DirectionSuffixes)
        {
            guiKeys.Add(ModConstants.LocInterruptionPrefix + suffix);
        }

        var guiRows = new List<string>(guiKeys.Count);
        foreach (string key in guiKeys)
        {
            guiRows.Add(localization.BuildTableRow(key));
        }
        InjectIntoTextSection(VanillaSymbols.TableGui, guiRows);
    }

    private static void InjectIntoTextSection(string tableScriptName, List<string> rowsToInsert)
    {
        List<string> table = ModLoader.GetTable(tableScriptName)
            ?? throw new InvalidOperationException($"[SpCo] Failed to load vanilla table '{tableScriptName}'.");

        if (table.Count > 0)
        {
            int headerSemis = CountChar(table[0], ';');
            if (headerSemis != ModConstants.ExpectedTableColumns)
            {
                throw new InvalidOperationException(
                    $"[SpCo] Unexpected column count in '{tableScriptName}': expected {ModConstants.ExpectedTableColumns} semicolons, found {headerSemis}.");
            }
        }

        // Remove any previously injected SpCo rows to stay idempotent.
        table.RemoveAll(row => row.StartsWith(ModConstants.ModTagLower + "_", StringComparison.Ordinal));

        int endIndex = table.FindIndex(row => row.StartsWith(VanillaSymbols.TableTextEndMarker, StringComparison.Ordinal));
        if (endIndex < 0)
        {
            throw new InvalidOperationException(
                $"[SpCo] Could not find '{VanillaSymbols.TableTextEndMarker}' marker in '{tableScriptName}'.");
        }

        table.InsertRange(endIndex, rowsToInsert);
        ModLoader.SetTable(table, tableScriptName);
    }

    private UndertaleGameObject RegisterCustomObjects()
    {
        UndertaleGameObject controllerObj = Msl.AddObject("o_spco_controller", isVisible: false, isPersistent: true, isAwake: true);

        UndertaleGameObject barkCombo = Msl.AddObject("o_combobox_spco_barkMode", "s_point", "o_combobox", isVisible: true, isPersistent: false, isAwake: true);
        Msl.AddNewEvent(barkCombo, ModFiles.GetCode("o_combobox_spco_barkMode_Create_0.gml"), EventType.Create, 0);
        Msl.AddNewEvent(barkCombo, ModFiles.GetCode("o_combobox_spco_barkMode_Other_24.gml"), EventType.Other, 24);
        Msl.AddNewEvent(barkCombo, ModFiles.GetCode("o_combobox_spco_barkMode_Step_0.gml"), EventType.Step, 0);
        Msl.AddNewEvent(barkCombo, ModFiles.GetCode("o_combobox_spco_barkMode_CleanUp_0.gml"), EventType.CleanUp, 0);

        UndertaleGameObject logCheckbox = Msl.AddObject("o_checkbox_spco_logMode", "s_point", "o_checkbox", isVisible: true, isPersistent: false, isAwake: true);
        Msl.AddNewEvent(logCheckbox, ModFiles.GetCode("o_combobox_spco_logMode_Create_0.gml"), EventType.Create, 0);

        return controllerObj;
    }

    private void RegisterGmlFunctions(PatchConfig config)
    {
        // Order: leaf helpers first, then callers.
        AddTemplatedFunction("scr_spco_settings_load.gml", "scr_spco_settings_load", config);
        AddTemplatedFunction("scr_spco_settings_save.gml", "scr_spco_settings_save", config);
        AddTemplatedFunction("scr_spco_settings_reset.gml", "scr_spco_settings_reset", config);
        AddPlainFunction("scr_spco_init.gml", "scr_spco_init");

        AddPlainFunction("scr_spco_direction_suffix.gml", "scr_spco_direction_suffix");
        AddPlainFunction("scr_spco_get_direction_from_player.gml", "scr_spco_get_direction_from_player");
        AddPlainFunction("scr_spco_get_spotted_log_key.gml", "scr_spco_get_spotted_log_key");

        AddPlainFunction("scr_spco_get_interruption_bark.gml", "scr_spco_get_interruption_bark");
        AddPlainFunction("scr_spco_combine_same_line.gml", "scr_spco_combine_same_line");
        AddPlainFunction("scr_spco_interruption_push.gml", "scr_spco_interruption_push");
        AddPlainFunction("scr_spco_interruption_pop.gml", "scr_spco_interruption_pop");
        AddPlainFunction("scr_spco_prepare_interruption.gml", "scr_spco_prepare_interruption");
        AddTemplatedFunction("scr_spco_queue_followup.gml", "scr_spco_queue_followup", config);
        AddPlainFunction("scr_spco_emit_followup.gml", "scr_spco_emit_followup");
        AddPlainFunction("scr_spco_tick_followup.gml", "scr_spco_tick_followup");

        AddPlainFunction("scr_spco_settings_game_ui.gml", "scr_spco_settings_game_ui");
    }

    private void AddPlainFunction(string gmlFileName, string functionName)
    {
        Msl.AddFunction(ModFiles.GetCode(gmlFileName), functionName);
    }

    private void AddTemplatedFunction(string gmlFileName, string functionName, PatchConfig config)
    {
        string gml = config.ApplyTemplate(ModFiles.GetCode(gmlFileName));
        Msl.AddFunction(gml, functionName);
    }

    private static void PatchVanillaHooks()
    {
        // 1. Boot initialization in o_dataLoader_Other_10 (right before instance_destroy()).
        Msl.LoadGML(VanillaSymbols.ObjectDataLoaderOther10)
            .MatchFrom("texture_prefetch(\"GUI\")")
            .InsertBelow("scr_spco_init();")
            .Save();

        // 2. Spotting log hook in scr_enemy_fog_visible_update.
        Msl.LoadGML(VanillaSymbols.ScriptEnemyFogVisibleUpdate)
            .MatchFrom("scr_actionsLog(\"enemyFOV\", [scr_actionsLogGetName(id, \"N/A\", -1, _colorTag)])")
            .ReplaceBy("scr_actionsLog(scr_spco_get_spotted_log_key(id), [scr_actionsLogGetName(id, \"N/A\", -1, _colorTag)]);")
            .Save();

        // 3. Interruption context push/pop in scr_stateAttack around the 3 player interruption speech branches.
        Msl.LoadGML(VanillaSymbols.ScriptStateAttack)
            .MatchFrom("if (object_index == o_bat)")
            .InsertAbove("var spcoPrevEnemy = scr_spco_interruption_push(id);")
            .MatchFrom("with (o_player)\nin_battle = true")
            .InsertAbove("scr_spco_interruption_pop(spcoPrevEnemy);")
            .Save();

        // 4. Interruption bark formatting & SeparatePreceding follow-up queueing in scr_random_speech.
        Msl.LoadGML(VanillaSymbols.ScriptRandomSpeech)
            .MatchFromUntil(
                "with (scr_voice_text(value, -4, argument4, 0, -39, argument5))",
                "scr_actionsLogSpeech((argument6 == noone ? id : argument6), argument0, value)")
            .ReplaceBy(@"                    var spcoRegularBark = value;
                    var spcoMode = scr_spco_prepare_interruption(argument0, value, id);
                    if (spcoMode != """")
                    {
                        value = global.spco_rendered_bark;
                    }
                    var spcoUnitText = scr_voice_text(value, -4, argument4, 0, -39, argument5);
                    with (spcoUnitText)
                    {
                        force_visible = _force_visible;
                    }
                    var spcoShouldLog = false;
                    var spcoLogSpeaker = (argument6 == noone) ? id : argument6;
                    if (_force_visible || scr_actionsLogVisible())
                    {
                        spcoShouldLog = true;
                        scr_actionsLogSpeech(spcoLogSpeaker, argument0, value);
                    }
                    if (spcoMode == ""separate"")
                    {
                        scr_spco_queue_followup(id, spcoUnitText, spcoRegularBark, argument0, argument4, 0, -39, spcoShouldLog, spcoLogSpeaker);
                    }")
            .Save();

        // 5. Settings -> MODS tab UI and Defaults reset (hooked via o_settings_tab so it works even though MSLE creates o_msl_menu_mod after PatchMod).
        Msl.LoadGML(VanillaSymbols.ObjectSettingsTabOther10)
            .MatchFrom("global.settingsMenuTab = object_index")
            .InsertBelow("if (object_get_name(object_index) == \"o_msl_menu_mod\")\n{\n    scr_spco_settings_game_ui(guiParent.rightContainer, guiParent.rightContainerWidth - 10, guiParent.depth);\n}")
            .Save();

        Msl.LoadGML(VanillaSymbols.ObjectSettingsTabOther11)
            .MatchAll()
            .InsertBelow("if (object_get_name(object_index) == \"o_msl_menu_mod\")\n{\n    scr_spco_settings_reset();\n}")
            .Save();
    }

    private static int CountChar(string text, char c)
    {
        int count = 0;
        for (int i = 0; i < text.Length; i++)
        {
            if (text[i] == c)
                count++;
        }
        return count;
    }
}
