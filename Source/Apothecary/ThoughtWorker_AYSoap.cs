using RimWorld;
using Verse;

namespace Apothecary;

public class ThoughtWorker_AYSoap : ThoughtWorker
{
    private readonly HediffDef AYHedCheckLavSoap = HediffDefAYSoaps.AYLavenderSoapHigh;

    protected override ThoughtState CurrentSocialStateInternal(Pawn p, Pawn otherPawn)
    {
        if (!otherPawn.RaceProps.Humanlike || !RelationsUtility.PawnsKnowEachOther(p, otherPawn))
        {
            return false;
        }

        if (!p.health.capacities.CapableOf(PawnCapacityDefOf.Breathing))
        {
            return false;
        }

        if (otherPawn.health == null)
        {
            return false;
        }

        var health = otherPawn.health;
        var hediffSet = health?.hediffSet;

        if (hediffSet?.GetFirstHediffOfDef(AYHedCheckLavSoap) != null)
        {
            return ThoughtState.ActiveAtStage(1);
        }

        return false;
    }

    [DefOf]
    private static class HediffDefAYSoaps
    {
        public static HediffDef AYLavenderSoapHigh;
    }
}