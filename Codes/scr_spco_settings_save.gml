function scr_spco_settings_save()
{
    var barkVal = __SPCO_DEFAULT_BARK_MODE__;
    var logVal = __SPCO_DEFAULT_LOG_MODE__;
    if (variable_global_exists("spco_barkMode"))
    {
        barkVal = floor(global.spco_barkMode);
    }
    if (variable_global_exists("spco_logMode"))
    {
        logVal = floor(global.spco_logMode);
    }
    if (barkVal < 0 || barkVal > 3)
    {
        barkVal = __SPCO_DEFAULT_BARK_MODE__;
    }
    if (logVal < 0 || logVal > 1)
    {
        logVal = __SPCO_DEFAULT_LOG_MODE__;
    }
    global.spco_barkMode = barkVal;
    global.spco_logMode = logVal;
    ini_open(__SPCO_INI_FILE__);
    ini_write_real(__SPCO_INI_SECTION__, "spco_barkMode", barkVal);
    ini_write_real(__SPCO_INI_SECTION__, "spco_logMode", logVal);
    ini_close();
}
