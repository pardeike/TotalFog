using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using RimBridgeServer.Sdk;
using RimWorld;
using TotalFog.Watchtowers;
using Verse;
using Verse.AI;

namespace TotalFog.BridgeTools;

public sealed class WatchtowerLookoutScenarios
{
    [Tool(
        "totalfog/watchtower_lookout_work",
        Description = "Exercise native lookout work assignment, priority, climbing, reload and drafting on a paused initialized save. Reloads the unchanged fixture."
    )]
    public static async Task<object> Run(
        IRimBridgeContext ctx,
        CancellationToken cancellationToken,
        string saveName
    )
    {
        var proof = RimBridgeEvidence.CreateManifest(
            "totalfog/watchtower_lookout_work",
            "lookout-work"
        );
        proof.saveName = saveName;
        var checkpoint = "TotalFog_Lookout_" + Guid.NewGuid().ToString("N");
        string checkpointPath = null;
        bool staged = false;
        bool oldPauseOnLoad = false;
        Pawn pawn = null;
        Pawn other = null;
        Building_Watchtower tower = null;
        WorkTypeDef surveillance = null;
        try
        {
            await On(() =>
            {
                var map = Find.CurrentMap;
                if (
                    map == null
                    || !Find.TickManager.Paused
                    || !map.GetVisibility().Initialized
                    || Compatibility.MultiplayerIntegration.Active
                )
                    throw new InvalidOperationException(
                        "Load and pause the named single-player fixture first."
                    );
                oldPauseOnLoad = Prefs.PauseOnLoad;
                staged = true;
                Prefs.PauseOnLoad = true;
                Find.PlaySettings.useWorkPriorities = true;
                surveillance = DefDatabase<WorkTypeDef>.GetNamed("TotalFog_Surveillance");
                Check(
                    "the native Work tab uses the existing Surveillance column",
                    PawnTableDefOf
                        .Work.columns.SingleOrDefault(column => column.workType == surveillance)
                        ?.defName == "WorkPriority_TotalFog_Surveillance"
                );
                var consoleWork = DefDatabase<WorkGiverDef>.GetNamed("SurveilCameraConsole");
                var workers = map
                    .mapPawns.FreeColonistsSpawned.Where(p =>
                        !p.Downed
                        && !p.InMentalState
                        && !p.WorkTypeIsDisabled(surveillance)
                        && p.health.capacities.CapableOf(PawnCapacityDefOf.Sight)
                        && p.health.capacities.CapableOf(PawnCapacityDefOf.Moving)
                    )
                    .ToArray();
                pawn = workers.First(p =>
                    !p.WorkTagIsDisabled(consoleWork.workTags)
                    && consoleWork.Worker.MissingRequiredCapacity(p) == null
                );
                other = workers.First(p => p != pawn);
                foreach (var worker in workers)
                {
                    worker.drafter.Drafted = false;
                    worker.jobs.ClearQueuedJobs();
                    worker.jobs.EndCurrentJob(JobCondition.InterruptForced, false);
                    worker.workSettings.DisableAll();
                    foreach (var need in worker.needs.AllNeeds)
                        need.CurLevelPercentage = 1f;
                    for (int hour = 0; hour < 24; hour++)
                        worker.timetable.SetAssignment(hour, TimeAssignmentDefOf.Work);
                }
                var center = map
                    .AllCells.Where(c => c.InHorDistOf(pawn.Position, 30))
                    .First(c =>
                        CellRect.CenteredOn(c, 4) is var rect
                        && rect.InBounds(map)
                        && rect.All(cell =>
                            cell.Standable(map)
                            && cell.GetThingList(map).All(t => t is Plant or Filth)
                        )
                    );
                foreach (var cell in CellRect.CenteredOn(center, 4))
                    map.fogGrid.Unfog(cell);
                tower = (Building_Watchtower)
                    ThingMaker.MakeThing(WatchtowerDefOf.TotalFog_Watchtower, ThingDefOf.Steel);
                tower.SetFaction(Faction.OfPlayer);
                GenSpawn.Spawn(tower, center, map, Rot4.East);
                Building_Watchtower.Move(pawn, tower.Approach + IntVec3.East);
                pawn.TryGetComp<CompFog>().FieldOfViewWatcher.UpdateFoV(true);
                Check("priority zero offers no lookout", Work(pawn)?.targetA.Thing != tower);
                pawn.workSettings.SetPriority(surveillance, 4);
                if (!map.areaManager.TryMakeNewAllowed(out var area))
                    throw new InvalidOperationException(
                        "The fixture has no free allowed area slot."
                    );
                area[pawn.Position] = true;
                area[tower.Approach] = true;
                pawn.playerSettings.AreaRestrictionInPawnCurrentMap = area;
                Check(
                    "an allowed ladder still requires an allowed deck",
                    Work(pawn)?.targetA.Thing != tower
                );
                area[tower.Approach] = false;
                area[tower.Position] = true;
                Check(
                    "an allowed deck still requires an allowed ladder",
                    Work(pawn)?.targetA.Thing != tower
                );
                pawn.playerSettings.AreaRestrictionInPawnCurrentMap = null;
                var wall = ThingMaker.MakeThing(ThingDefOf.Wall, ThingDefOf.Steel);
                GenSpawn.Spawn(wall, tower.Approach, map);
                Check(
                    "open sides cannot substitute for a blocked ladder",
                    Work(pawn)?.targetA.Thing != tower
                );
                wall.Destroy();

                var console = (Building_VisionConsole)ThingMaker.MakeThing(FogDefOf.CameraConsole);
                console.SetFaction(Faction.OfPlayer);
                GenSpawn.Spawn(console, center + IntVec3.North * 3, map);
                bool oldWatcher = FogSettings.NeedWatcher;
                try
                {
                    FogSettings.NeedWatcher = true;
                    var power = console.GetComp<CompPowerTrader>();
                    power.PowerOn = true;
                    Check(
                        "a working camera console takes priority over an empty tower",
                        Work(pawn)?.targetA.Thing == console
                    );
                    power.PowerOn = false;
                    Check(
                        "an unpowered console leaves the lookout available",
                        Work(pawn)?.targetA.Thing == tower
                    );
                }
                finally
                {
                    FogSettings.NeedWatcher = oldWatcher;
                    console.Destroy();
                }

                Building_Watchtower.Move(other, tower.Approach + IntVec3.North);
                other.TryGetComp<CompFog>().FieldOfViewWatcher.UpdateFoV(true);
                other.workSettings.SetPriority(surveillance, 4);
                Check(
                    "the second worker can take the vacant tower",
                    Work(other)?.targetA.Thing == tower
                );
                pawn.jobs.CheckForJobOverride();
                Check(
                    "native scheduler assigns an undrafted lookout",
                    Assigned(),
                    pawn.CurJob?.def.defName
                );
                Check(
                    "the second worker cannot take a reserved tower",
                    Work(other)?.targetA.Thing != tower
                );
                other.workSettings.SetPriority(surveillance, 0);
            });
            await WaitFor("the assigned worker climbs and provides sight", Watching);

            int lookoutJobId = 0;
            string pawnId = null,
                towerId = null;
            await On(() =>
            {
                lookoutJobId = pawn.CurJob.loadID;
                pawnId = pawn.ThingID;
                towerId = tower.ThingID;
                checkpointPath = GenFilePaths.FilePathForSavedGame(checkpoint);
            });
            var saved = await ctx.Tools.CallAsync(
                "rimworld/save_game",
                new { saveName = checkpoint },
                cancellationToken: cancellationToken
            );
            Check("save active lookout", saved.Succeeded() && File.Exists(checkpointPath));
            Check("reload active lookout", await Load(checkpoint, cancellationToken));
            await On(() =>
            {
                var map = Find.CurrentMap;
                pawn = map.mapPawns.FreeColonistsSpawned.Single(p => p.ThingID == pawnId);
                tower = map.GetComponent<MapComponent_Watchtowers>()
                    .Towers.Single(t => t.ThingID == towerId);
                Check(
                    "reload retains work priority, active job and elevated sight",
                    Watching()
                        && Assigned()
                        && pawn.CurJob.loadID == lookoutJobId
                        && pawn.workSettings.GetPriority(surveillance) == 4
                );

                pawn.workSettings.SetPriority(surveillance, 0);
                Check(
                    "disable work starts native descent",
                    pawn.CurJob?.def == WatchtowerDefOf.TotalFog_WatchtowerDescend
                );
            });
            await WaitFor(
                "the disabled lookout returns to ground",
                () => tower.Occupant == null && !tower.OccupiedRect().Contains(pawn.Position)
            );
            await On(() =>
            {
                pawn.workSettings.SetPriority(surveillance, 4);
                pawn.jobs.CheckForJobOverride();
            });
            await WaitFor("re-enabling work staffs the tower again", Watching);
            await On(() =>
            {
                lookoutJobId = pawn.CurJob.loadID;
                pawn.drafter.Drafted = true;
                pawn.workSettings.SetPriority(surveillance, 0);
                Check(
                    "drafting detaches work priority while retaining the hold",
                    Watching()
                        && pawn.CurJob.loadID == lookoutJobId
                        && pawn.CurJob.workGiverDef == null
                );
            });
            await Step(GenDate.TicksPerHour + 10, timeoutMs: 60_000);
            await On(() =>
                Check(
                    "drafted hold outlives a work shift",
                    Watching() && pawn.CurJob.loadID == lookoutJobId
                )
            );
            await On(() =>
            {
                pawn.drafter.Drafted = false;
                pawn.workSettings.SetPriority(surveillance, 4);
            });
            await WaitFor(
                "ordinary work reacquires the tower after undrafting",
                () => Watching() && Assigned()
            );

            await On(() =>
            {
                for (int hour = 0; hour < 24; hour++)
                    pawn.timetable.SetAssignment(hour, TimeAssignmentDefOf.Sleep);
            });
            await WaitFor(
                "the sleep schedule ends an active lookout shift",
                () => tower.Occupant == null,
                2 * FogSettings.TowerClimbTicks + 120
            );
            await On(() =>
            {
                Check(
                    "the sleep schedule also prevents a new shift",
                    Work(pawn)?.targetA.Thing != tower
                );
                for (int hour = 0; hour < 24; hour++)
                    pawn.timetable.SetAssignment(hour, TimeAssignmentDefOf.Work);
                pawn.jobs.CheckForJobOverride();
            });
            await WaitFor("returning to work staffs the tower", Watching);

            int remaining = await ctx.MainThread.InvokeAsync(
                () => ((JobDriver_Watchtower)pawn.jobs.curDriver).WatchTicksRemaining,
                cancellationToken
            );
            await Step(remaining - 1, timeoutMs: 60_000);
            var cleaning = DefDatabase<WorkGiverDef>.GetNamed("CleanFilth");
            await On(() =>
            {
                Check("the assigned worker keeps watch for the full shift", Watching());
                var map = tower.Map;
                foreach (var worker in map.mapPawns.FreeColonistsSpawned.ToArray())
                    worker.workSettings.SetPriority(cleaning.workType, worker == pawn ? 1 : 0);
                var cleaningCell = tower.Approach + IntVec3.East;
                map.terrainGrid.SetTerrain(cleaningCell, TerrainDefOf.Concrete);
                map.areaManager.Home[cleaningCell] = true;
                if (
                    !FilthMaker.TryMakeFilth(
                        cleaningCell,
                        map,
                        ThingDefOf.Filth_Dirt,
                        out var filth
                    )
                )
                    throw new InvalidOperationException("Could not stage dirt for cleaning.");
                // Native Cleaning ignores filth for 600 ticks after it grows.
                filth.growTick = GenTicks.TicksGame - 600;
                Check(
                    "native cleaning is available when the shift ends",
                    ((WorkGiver_Scanner)cleaning.Worker).HasJobOnThing(pawn, filth)
                );
            });
            await WaitFor(
                "the shift yields on the ground to higher-priority cleaning",
                () =>
                    tower.Occupant == null
                    && pawn.CurJob?.workGiverDef?.workType == cleaning.workType,
                2 * FogSettings.TowerClimbTicks + 500
            );
        }
        catch (Exception exception)
        {
            proof.errors.Add(new RimBridgeEvidenceError { message = exception.ToString() });
        }
        finally
        {
            if (staged)
            {
                bool restored = await Load(saveName, CancellationToken.None);
                proof.assertions.Add(
                    RimBridgeEvidence.IsTrue("reload unchanged fixture", restored)
                );
                await ctx.MainThread.InvokeAsync(
                    () => Prefs.PauseOnLoad = oldPauseOnLoad,
                    CancellationToken.None
                );
                if (File.Exists(checkpointPath))
                    File.Delete(checkpointPath);
            }
        }
        RimBridgeEvidence.Complete(proof);
        return proof;

        bool Assigned() =>
            pawn.CurJob?.def == WatchtowerDefOf.TotalFog_WatchtowerWatch
            && pawn.CurJob.targetA.Thing == tower
            && pawn.CurJob.workGiverDef?.workType == surveillance
            && !pawn.CurJob.playerForced
            && !pawn.Drafted;
        bool Watching() => tower.Occupant == pawn && tower.ProvidesSight && tower.Elevation == 1;
        static Job Work(Pawn worker) => new JobGiver_Work().TryIssueJobPackage(worker, default).Job;
        Task On(Action action) => ctx.MainThread.InvokeAsync(action, cancellationToken);
        async Task<bool> Load(string name, CancellationToken token) =>
            (
                await ctx.Tools.CallAsync(
                    "rimworld/load_game_ready",
                    new
                    {
                        saveName = name,
                        readiness = "visual",
                        pauseIfNeeded = true,
                    },
                    cancellationToken: token
                )
            ).Succeeded();
        void Check(string name, bool pass, object actual = null)
        {
            proof.assertions.Add(RimBridgeEvidence.IsTrue(name, pass, details: actual));
            if (!pass)
                throw new InvalidOperationException(name);
        }
        async Task Step(int ticks, int timeoutMs = 10_000)
        {
            var result = await ctx.Game.StepTicksAsync(
                ticks,
                new RimBridgeTickOptions { TimeoutMs = timeoutMs },
                cancellationToken
            );
            if (!result.Success)
                throw new InvalidOperationException("Native stepping: " + result.Status);
        }
        async Task WaitFor(string name, Func<bool> test, int limit = 1200)
        {
            for (int elapsed = 0; elapsed <= limit; elapsed += 10)
            {
                if (await ctx.MainThread.InvokeAsync(test, cancellationToken))
                {
                    Check(name, true);
                    return;
                }
                if (elapsed < limit)
                    await Step(10);
            }
            await On(() =>
                Check(
                    name,
                    false,
                    new
                    {
                        job = pawn.CurJob?.def.defName,
                        occupation = tower.Occupant?.ThingID,
                        tower.Elevation,
                    }
                )
            );
        }
    }
}
