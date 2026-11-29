function scr_spco_emit_followup()
{
    var pendingPlayer = argument0;
    var regularBark = argument1;
    var speechTag = argument2;
    var speechColor = argument3;
    var offsetX = argument4;
    var offsetY = argument5;
    var shouldLog = argument6;
    var logSpeaker = argument7;

    if (!instance_exists(pendingPlayer))
    {
        exit;
    }

    global.spco_emitting_followup = true;
    with (pendingPlayer)
    {
        scr_voice_text(regularBark, -4, speechColor, offsetX, offsetY, 0);
    }
    if (shouldLog && scr_actionsLogVisible(pendingPlayer))
    {
        var speakerInst = (logSpeaker != noone && instance_exists(logSpeaker)) ? logSpeaker : pendingPlayer;
        scr_actionsLogSpeech(speakerInst, speechTag, regularBark);
    }
    global.spco_emitting_followup = false;
}
