function scr_spco_settings_reset()
{
    ini_open(__SPCO_INI_FILE__);
    ini_section_delete(__SPCO_INI_SECTION__);
    ini_close();
    global.spco_barkMode = __SPCO_DEFAULT_BARK_MODE__;
    global.spco_logMode = __SPCO_DEFAULT_LOG_MODE__;
}
