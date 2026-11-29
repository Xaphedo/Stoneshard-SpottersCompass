function scr_spco_direction_suffix()
{
    var dirIndex = argument0;
    switch (dirIndex)
    {
        case 0:
            return "East";
        case 1:
            return "NorthEast";
        case 2:
            return "North";
        case 3:
            return "NorthWest";
        case 4:
            return "West";
        case 5:
            return "SouthWest";
        case 6:
            return "South";
        case 7:
            return "SouthEast";
    }
    return "";
}
