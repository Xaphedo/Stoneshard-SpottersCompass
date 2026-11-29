function scr_spco_tick_followup()
{
    if (!variable_global_exists("spco_followup_active") || !global.spco_followup_active)
    {
        exit;
    }

    var pendingPlayer = global.spco_followup_player;
    var pendingText = global.spco_followup_text;

    if (!instance_exists(o_player) || room != global.spco_followup_room || pendingPlayer == noone || !instance_exists(pendingPlayer))
    {
        global.spco_followup_active = false;
        exit;
    }

    var barkMode = 0;
    if (variable_global_exists("spco_barkMode"))
    {
        barkMode = floor(global.spco_barkMode);
    }
    if (barkMode != 1 || global.voice_off)
    {
        global.spco_followup_active = false;
        exit;
    }

    var isCutscene = false;
    with (pendingPlayer)
    {
        isCutscene = scr_is_cutscene();
    }
    if (isCutscene)
    {
        global.spco_followup_active = false;
        exit;
    }

    if (pendingText != noone)
    {
        var textCount = instance_number(o_unit_text);
        for (var i = 0; i < textCount; i++)
        {
            var textInst = instance_find(o_unit_text, i);
            if (instance_exists(textInst))
            {
                if (textInst.owner == pendingPlayer && textInst != pendingText)
                {
                    global.spco_followup_active = false;
                    exit;
                }
            }
        }
    }

    var dtSec = max(0, delta_time / 1000000);
    global.spco_followup_timer -= dtSec;
    var precedingGone = (pendingText != noone && !instance_exists(pendingText));
    if (global.spco_followup_timer > 0 && !precedingGone)
    {
        exit;
    }

    var regularBark = global.spco_followup_bark;
    var speechTag = global.spco_followup_tag;
    var speechColor = global.spco_followup_color;
    var offsetX = global.spco_followup_ox;
    var offsetY = global.spco_followup_oy;
    var shouldLog = global.spco_followup_should_log;
    var logSpeaker = global.spco_followup_log_speaker;

    global.spco_followup_active = false;

    if (variable_instance_exists(pendingPlayer, "can_speak") && !variable_instance_get(pendingPlayer, "can_speak"))
    {
        exit;
    }

    scr_spco_emit_followup(pendingPlayer, regularBark, speechTag, speechColor, offsetX, offsetY, shouldLog, logSpeaker);
}
