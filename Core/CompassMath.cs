using System;

namespace SpottersCompass.Core;

public static class CompassMath
{
    /// <summary>
    /// Computes the 8-way cardinal direction from <paramref name="fromX"/>/<paramref name="fromY"/>
    /// to <paramref name="toX"/>/<paramref name="toY"/> in GameMaker room/grid coordinates
    /// (+X = East, +Y = South), matching GML <c>point_direction</c> and <c>scr_actionsLogGetDirection</c>.
    /// </summary>
    public static CardinalDirection FromDelta(double fromX, double fromY, double toX, double toY)
    {
        double dx = toX - fromX;
        double dy = toY - fromY;
        if (dx == 0.0 && dy == 0.0)
            return CardinalDirection.Unknown;

        // GameMaker's Y axis points downward, so invert dy for standard counterclockwise angle (0 = East, 90 = North).
        double degrees = Math.Atan2(-dy, dx) * (180.0 / Math.PI);
        if (degrees < 0.0)
            degrees += 360.0;

        int index = (int)Math.Floor(((degrees + 22.5) % 360.0) / 45.0);
        return index switch
        {
            0 => CardinalDirection.East,
            1 => CardinalDirection.NorthEast,
            2 => CardinalDirection.North,
            3 => CardinalDirection.NorthWest,
            4 => CardinalDirection.West,
            5 => CardinalDirection.SouthWest,
            6 => CardinalDirection.South,
            7 => CardinalDirection.SouthEast,
            _ => CardinalDirection.Unknown,
        };
    }

    public static string ToKeySuffix(CardinalDirection direction) => direction switch
    {
        CardinalDirection.East => "East",
        CardinalDirection.NorthEast => "NorthEast",
        CardinalDirection.North => "North",
        CardinalDirection.NorthWest => "NorthWest",
        CardinalDirection.West => "West",
        CardinalDirection.SouthWest => "SouthWest",
        CardinalDirection.South => "South",
        CardinalDirection.SouthEast => "SouthEast",
        _ => string.Empty,
    };
}
