function scr_spco_combine_same_line()
{
    var dirBark = argument0;
    var regularBark = argument1;
    var fmt = "{0} {1}";
    if (ds_map_exists(global.color_hovers_text, "spco_bark_combine"))
    {
        var found = ds_map_find_value(global.color_hovers_text, "spco_bark_combine");
        if (is_string(found) && found != "")
        {
            fmt = found;
        }
    }
    var pos0 = string_pos("{0}", fmt);
    var pos1 = string_pos("{1}", fmt);
    if (pos0 > 0 && pos1 > 0)
    {
        if (pos0 < pos1)
        {
            var partA = string_copy(fmt, 1, pos0 - 1);
            var partB = string_copy(fmt, pos0 + 3, pos1 - (pos0 + 3));
            var partC = string_delete(fmt, 1, pos1 + 2);
            return partA + dirBark + partB + regularBark + partC;
        }
        else
        {
            var partA2 = string_copy(fmt, 1, pos1 - 1);
            var partB2 = string_copy(fmt, pos1 + 3, pos0 - (pos1 + 3));
            var partC2 = string_delete(fmt, 1, pos0 + 2);
            return partA2 + regularBark + partB2 + dirBark + partC2;
        }
    }
    return dirBark + " " + regularBark;
}
