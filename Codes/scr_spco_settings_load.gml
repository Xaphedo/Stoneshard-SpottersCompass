function scr_spco_settings_load()
{
    var barkVal = __SPCO_DEFAULT_BARK_MODE__;
    var logVal = __SPCO_DEFAULT_LOG_MODE__;
    ini_open(__SPCO_INI_FILE__);
    barkVal = floor(ini_read_real(__SPCO_INI_SECTION__, "spco_barkMode", __SPCO_DEFAULT_BARK_MODE__));
    logVal = floor(ini_read_real(__SPCO_INI_SECTION__, "spco_logMode", __SPCO_DEFAULT_LOG_MODE__));
    ini_close();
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
}
