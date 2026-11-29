function scr_spco_init()
{
    global.spco_active_enemy = noone;
    global.spco_emitting_followup = false;
    global.spco_rendered_bark = "";
    global.spco_followup_active = false;
    global.spco_followup_player = noone;
    global.spco_followup_text = noone;
    global.spco_followup_bark = "";
    global.spco_followup_tag = "";
    global.spco_followup_color = 16777215;
    global.spco_followup_ox = 0;
    global.spco_followup_oy = -39;
    global.spco_followup_room = -1;
    global.spco_followup_timer = 0;
    global.spco_followup_should_log = false;
    global.spco_followup_log_speaker = noone;
    scr_spco_settings_load();
    if (!instance_exists(o_spco_controller))
    {
        instance_create_depth(0, 0, 0, o_spco_controller);
    }
}
