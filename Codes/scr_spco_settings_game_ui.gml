function scr_spco_settings_game_ui()
{
    var parentContainer = argument0;
    var headerWidth = argument1;
    var uiDepth = argument2;

    var sectionContainer = scr_guiCreateContainer(parentContainer, o_guiContainerEmpty, uiDepth, 0, 0, 2);
    var headerInst = scr_guiCreateSimple(sectionContainer, o_settings_menu_header, uiDepth - 1);
    headerInst.text = "Spotter's Compass";
    headerInst.image_xscale = headerWidth;
    headerInst.image_yscale = 26;
    scr_guiSizeUpdate(headerInst, headerInst.image_xscale, headerInst.image_yscale);

    var buttonsContainer = scr_guiCreateContainer(sectionContainer, o_guiContainerEmpty, uiDepth, 0, 0, 2);
    scr_guiContainerSpaceUpdate(buttonsContainer, 5, 0, 0, 0);
    scr_guiContainerChildrenSpaceUpdate(buttonsContainer, 0, 5);

    var labelColor = make_colour_rgb(149, 121, 106);
    var barkLabel = ds_map_find_value_ext(global.color_hovers_text, "spco_setting_bark_label", "Enemy bark with direction");
    scr_guiCreateText(buttonsContainer, uiDepth - 1, 0, 0, barkLabel, labelColor);
    scr_guiCreateCombobox(buttonsContainer, o_combobox_spco_barkMode, uiDepth - 1, 0, 0, "N/A");

    scr_guiCreateCheckbox(buttonsContainer, o_checkbox_spco_logMode, uiDepth - 1);
}
