event_inherited();
text = ds_map_find_value_ext(global.color_hovers_text, "spco_setting_log_label", "Direction in the spotted log");
selected = !(variable_global_exists("spco_logMode") && floor(global.spco_logMode) != 0);
simpleHoverText = ds_map_find_value_ext(global.color_hovers_text, "spco_setting_log_tooltip", "");
drawHover = (simpleHoverText != "");
