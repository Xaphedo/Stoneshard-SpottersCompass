event_inherited();
var optSame = ds_map_find_value_ext(global.color_hovers_text, "spco_setting_bark_same_line", "Same line as default bark");
var optSep = ds_map_find_value_ext(global.color_hovers_text, "spco_setting_bark_separate", "Extra bark, before default");
var optRep = ds_map_find_value_ext(global.color_hovers_text, "spco_setting_bark_replace", "Replace default bark");
var optDis = ds_map_find_value_ext(global.color_hovers_text, "spco_setting_disabled", "Disabled");
ds_list_add(optionsNamesList, optSame, optSep, optRep, optDis);
ds_list_add(optionsValuesList, 0, 1, 2, 3);
var currentVal = 0;
if (variable_global_exists("spco_barkMode"))
{
    currentVal = floor(global.spco_barkMode);
}
optionIndex = ds_list_find_index(optionsValuesList, currentVal);
if (optionIndex == -1)
{
    optionIndex = 0;
    global.spco_barkMode = 0;
}
