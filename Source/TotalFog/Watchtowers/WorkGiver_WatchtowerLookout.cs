using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace TotalFog.Watchtowers;

public sealed class WorkGiver_WatchtowerLookout : WorkGiver_Scanner
{
    // The tower is impassable for pathfinding. Only the rotated ladder
    // approach is an entry, so the scanner must use our reachability check.
    public override bool AllowUnreachable => true;

    public override ThingRequest PotentialWorkThingRequest =>
        ThingRequest.ForDef(WatchtowerDefOf.TotalFog_Watchtower);

    public override IEnumerable<Thing> PotentialWorkThingsGlobal(Pawn pawn) =>
        pawn.Map.GetComponent<MapComponent_Watchtowers>().Towers;

    public override bool HasJobOnThing(Pawn pawn, Thing t, bool forced = false) =>
        t is Building_Watchtower tower && CanStartShift(pawn, tower);

    public override Job JobOnThing(Pawn pawn, Thing t, bool forced = false)
    {
        var job = JobMaker.MakeJob(WatchtowerDefOf.TotalFog_WatchtowerWatch, t);
        job.count = GenDate.TicksPerHour;
        job.workGiverDef = def;
        return job;
    }

    internal static bool CanStartShift(Pawn pawn, Building_Watchtower tower) =>
        CanKeepWatch(pawn, tower)
        && !JobDriver_Watchtower.NeedsWatchBreak(pawn)
        && TowerPresentation.TowerFor(pawn) == null
        && pawn.CanReserve(tower)
        && tower.CanEnter(pawn, danger: pawn.NormalMaxDanger());

    internal static bool CanKeepWatch(Pawn pawn, Building_Watchtower tower)
    {
        var assignment = pawn.timetable?.CurrentAssignment;
        var giver = WatchtowerDefOf.TotalFog_WatchtowerLookout;
        return tower?.ApproachClear == true
            && tower.Map == pawn.Map
            && tower.Faction == Faction.OfPlayer
            && pawn.IsColonistPlayerControlled
            && !pawn.Drafted
            && !pawn.Downed
            && !pawn.WorkTypeIsDisabled(giver.workType)
            && giver.Worker.MissingRequiredCapacity(pawn) == null
            && (
                assignment == null
                || assignment == TimeAssignmentDefOf.Work
                || assignment == TimeAssignmentDefOf.Anything
            )
            && !pawn.IsBurning()
            && !tower.IsBurning()
            && !tower.IsForbidden(pawn)
            && !tower.Position.IsForbidden(pawn)
            && !tower.Approach.IsForbidden(pawn)
            && tower.Map.designationManager.DesignationOn(tower, DesignationDefOf.Deconstruct)
                == null;
    }
}
