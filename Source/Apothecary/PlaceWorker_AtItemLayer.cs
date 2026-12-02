using System.Linq;
using Verse;

namespace Apothecary;

public class PlaceWorker_AtItemLayer : PlaceWorker
{
    public override AcceptanceReport AllowsPlacing(BuildableDef checkingDef, IntVec3 loc, Rot4 rot, Map map,
        Thing thingToIgnore = null, Thing thing = null)
    {
        if (!loc.InBounds(map))
        {
            return false;
        }

        if (loc.Filled(map))
        {
            return false;
        }

        var list = map.thingGrid.ThingsListAt(loc);
        foreach (var thingy in list.Select(t => t.def))
        {
            if (thingy.IsBlueprint || thingy.IsFrame)
            {
                return false;
            }

            switch (thingy.category)
            {
                case ThingCategory.Plant:
                case ThingCategory.Building when thingy.surfaceType != SurfaceType.Item:
                case ThingCategory.Item:
                    return false;
            }
        }

        return true;
    }
}