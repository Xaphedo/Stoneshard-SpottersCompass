function scr_spco_get_direction_from_player()
{
    var targetInst = argument0;
    if (targetInst == noone || !instance_exists(targetInst))
    {
        return -1;
    }
    if (!instance_exists(o_player))
    {
        return -1;
    }
    var playerInst = o_player.id;
    if (!instance_exists(playerInst))
    {
        return -1;
    }

    if (variable_instance_exists(playerInst, "grid_x") && variable_instance_exists(playerInst, "grid_y")
        && variable_instance_exists(targetInst, "grid_x") && variable_instance_exists(targetInst, "grid_y"))
    {
        var pGx = variable_instance_get(playerInst, "grid_x");
        var pGy = variable_instance_get(playerInst, "grid_y");
        var tGx = variable_instance_get(targetInst, "grid_x");
        var tGy = variable_instance_get(targetInst, "grid_y");
        if (is_numeric(pGx) && is_numeric(pGy) && is_numeric(tGx) && is_numeric(tGy))
        {
            if (tGx != pGx || tGy != pGy)
            {
                var gridDeg = point_direction(pGx, pGy, tGx, tGy);
                return floor(((gridDeg + 22.5) % 360) / 45);
            }
        }
    }

    if (is_numeric(playerInst.x) && is_numeric(playerInst.y) && is_numeric(targetInst.x) && is_numeric(targetInst.y))
    {
        if (targetInst.x != playerInst.x || targetInst.y != playerInst.y)
        {
            var roomDeg = point_direction(playerInst.x, playerInst.y, targetInst.x, targetInst.y);
            return floor(((roomDeg + 22.5) % 360) / 45);
        }
    }

    return -1;
}
