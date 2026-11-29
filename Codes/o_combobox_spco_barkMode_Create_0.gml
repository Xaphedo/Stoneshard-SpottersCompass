event_inherited();
image_xscale = 220;
scr_guiSizeUpdate(id, image_xscale, image_yscale);
buttonWidth = image_xscale - 4;
textOffsetX = 0;
hoverID = -4;
hoverPlacementsArray = [0, 1, 0, 0];
simpleHoverColor = make_colour_rgb(149, 121, 106);
simpleHoverText = ds_map_find_value_ext(global.color_hovers_text, "spco_setting_bark_tooltip", "");
