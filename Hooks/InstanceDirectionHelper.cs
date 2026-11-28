using StoneForge;
using SpottersCompass.Core;

namespace SpottersCompass.Hooks;

internal static class InstanceDirectionHelper
{
    public static CardinalDirection GetDirectionFromPlayer(Instance target)
    {
        if (target.IsNone || !target.Exists)
            return CardinalDirection.Unknown;

        Instance player = Player.Instance;
        if (player.IsNone || !player.Exists)
            return CardinalDirection.Unknown;

        if (TryReadPair(player, VanillaSymbols.VarGridX, VanillaSymbols.VarGridY, out double pGx, out double pGy)
            && TryReadPair(target, VanillaSymbols.VarGridX, VanillaSymbols.VarGridY, out double tGx, out double tGy))
        {
            CardinalDirection gridDir = CompassMath.FromDelta(pGx, pGy, tGx, tGy);
            if (gridDir != CardinalDirection.Unknown)
                return gridDir;
        }

        if (TryReadPair(player, VanillaSymbols.VarX, VanillaSymbols.VarY, out double pX, out double pY)
            && TryReadPair(target, VanillaSymbols.VarX, VanillaSymbols.VarY, out double tX, out double tY))
        {
            return CompassMath.FromDelta(pX, pY, tX, tY);
        }

        return CardinalDirection.Unknown;
    }

    private static bool TryReadPair(Instance instance, string xVar, string yVar, out double x, out double y)
    {
        GmValue vx = instance.Get(xVar);
        GmValue vy = instance.Get(yVar);
        if (vx.Kind == GmKind.Real && vy.Kind == GmKind.Real)
        {
            x = vx.AsReal;
            y = vy.AsReal;
            return true;
        }

        x = 0.0;
        y = 0.0;
        return false;
    }
}
