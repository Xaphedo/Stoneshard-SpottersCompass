function scr_spco_queue_followup()
{
    var playerInst = argument0;
    var precedingText = argument1;
    var regularBark = argument2;
    var speechTag = argument3;
    var speechColor = argument4;
    var offsetX = argument5;
    var offsetY = argument6;
    var shouldLog = argument7;
    var logSpeaker = argument8;

    if (playerInst == noone || !instance_exists(playerInst))
    {
        global.spco_followup_active = false;
        exit;
    }

    global.spco_followup_active = true;
    global.spco_followup_player = playerInst;
    global.spco_followup_text = precedingText;
    global.spco_followup_bark = regularBark;
    global.spco_followup_tag = speechTag;
    global.spco_followup_color = speechColor;
    global.spco_followup_ox = offsetX;
    global.spco_followup_oy = offsetY;
    global.spco_followup_room = room;
    global.spco_followup_timer = __SPCO_FOLLOWUP_DELAY__;
    global.spco_followup_should_log = shouldLog;
    global.spco_followup_log_speaker = logSpeaker;
}
