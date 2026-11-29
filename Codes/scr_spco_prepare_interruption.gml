function scr_spco_prepare_interruption()
{
    var speechTag = argument0;
    var regularBark = argument1;
    var speakerInst = argument2;

    if (variable_global_exists("spco_emitting_followup") && global.spco_emitting_followup)
    {
        return "";
    }
    if (!variable_global_exists("spco_active_enemy") || global.spco_active_enemy == noone)
    {
        return "";
    }
    if (!is_string(speechTag) || speechTag == "")
    {
        return "";
    }
    if (!is_string(regularBark) || regularBark == "")
    {
        return "";
    }
    if (!instance_exists(o_player) || speakerInst != o_player.id)
    {
        return "";
    }

    var barkMode = 0;
    if (variable_global_exists("spco_barkMode"))
    {
        barkMode = floor(global.spco_barkMode);
    }
    if (barkMode == 3)
    {
        return "";
    }

    var dirIndex = scr_spco_get_direction_from_player(global.spco_active_enemy);
    if (dirIndex < 0)
    {
        return "";
    }

    var dirBark = scr_spco_get_interruption_bark(dirIndex);
    if (dirBark == "")
    {
        return "";
    }

    global.spco_followup_active = false;

    if (barkMode == 2 || speechTag == "interruption")
    {
        global.spco_rendered_bark = dirBark;
        return "replace";
    }

    if (barkMode == 1)
    {
        global.spco_rendered_bark = dirBark;
        return "separate";
    }

    global.spco_rendered_bark = scr_spco_combine_same_line(dirBark, regularBark);
    return "same_line";
}
