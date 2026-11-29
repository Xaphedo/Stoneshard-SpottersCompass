function scr_spco_get_interruption_bark()
{
    var dirIndex = argument0;
    var suffix = scr_spco_direction_suffix(dirIndex);
    if (suffix == "")
    {
        return "";
    }
    var key = "spco_interruption_" + suffix;
    if (!ds_map_exists(global.color_hovers_text, key))
    {
        return "";
    }
    var rawText = ds_map_find_value(global.color_hovers_text, key);
    if (!is_string(rawText) || rawText == "")
    {
        return "";
    }
    if (string_pos(" / ", rawText) > 0 || string_pos("[", rawText) > 0)
    {
        var resolved = scr_dialog_text_choose_gender(rawText);
        if (is_string(resolved) && resolved != "")
        {
            return resolved;
        }
        var sepPos = string_pos(" / ", rawText);
        if (sepPos > 0)
        {
            return string_copy(rawText, 1, sepPos - 1);
        }
    }
    return rawText;
}
