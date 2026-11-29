function scr_spco_get_spotted_log_key()
{
    var enemyInst = argument0;
    if (variable_global_exists("spco_logMode") && global.spco_logMode != 0)
    {
        return "enemyFOV";
    }
    var dirIndex = scr_spco_get_direction_from_player(enemyInst);
    if (dirIndex < 0)
    {
        return "enemyFOV";
    }
    var suffix = scr_spco_direction_suffix(dirIndex);
    if (suffix == "")
    {
        return "enemyFOV";
    }
    var key = "spco_log_spotted_" + suffix;
    if (ds_map_exists(global.actionsLogText, key))
    {
        return key;
    }
    return "enemyFOV";
}
