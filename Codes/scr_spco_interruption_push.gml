function scr_spco_interruption_push()
{
    var enemyInst = argument0;
    var prevEnemy = noone;
    if (variable_global_exists("spco_active_enemy"))
    {
        prevEnemy = global.spco_active_enemy;
    }
    global.spco_active_enemy = enemyInst;
    return prevEnemy;
}
