using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;
using Verse.AI;

namespace Lilly.PawnReleaseOrders
{
    /// <summary>
    /// Assigns vanilla Rescue/Arrest jobs to pawns released from spawned buildings.
    /// Jobs are queued after the rescuer's current work rather than interrupting it.
    /// </summary>
    internal static class ReleasedPawnOrderUtility
    {
        public static void HandleReleasedPawn(Pawn target, Map map)
        {
            if (target == null || map == null || target.Destroyed || target.Dead ||
                !target.Spawned || target.Map != map || PawnReleaseOrdersMod.Settings == null)
            {
                return;
            }

            bool hostile = target.Faction != null && target.Faction.HostileTo(Faction.OfPlayer);
            if (hostile)
            {
                if (PawnReleaseOrdersMod.Settings.AutoArrestHostiles)
                {
                    QueueArrest(target, map);
                }

                return;
            }

            if (PawnReleaseOrdersMod.Settings.AutoRescueDownedNonHostiles && target.Downed &&
                IsVanillaRescueTarget(target))
            {
                QueueRescue(target, map);
            }
        }

        private static void QueueRescue(Pawn target, Map map)
        {
            if (HasActiveJobTargetingPawn(map, JobDefOf.Rescue, target))
            {
                return;
            }

            foreach (Pawn rescuer in GetAvailableWorkers(map))
            {
                if (!HealthAIUtility.CanRescueNow(rescuer, target, true) ||
                    !rescuer.CanReach(target, PathEndMode.OnCell, Danger.Deadly, false, false, TraverseMode.ByPawn) ||
                    !rescuer.CanReserve(target, 1, -1, null, false))
                {
                    continue;
                }

                Building_Bed bed = RestUtility.FindBedFor(target, rescuer, false, false, null);
                if (bed == null)
                {
                    bed = RestUtility.FindBedFor(target, rescuer, false, true, null);
                }

                if (bed == null)
                {
                    continue;
                }

                Job job = JobMaker.MakeJob(JobDefOf.Rescue, target, bed);
                job.count = 1;
                if (rescuer.jobs.TryTakeOrderedJob(job, new JobTag?(JobTag.Misc), true))
                {
                    return;
                }
            }
        }

        private static void QueueArrest(Pawn target, Map map)
        {
            if (HasActiveJobTargetingPawn(map, JobDefOf.Arrest, target))
            {
                return;
            }

            // Match the vanilla arrest menu restriction for guilty downed pawns.
            if (target.Downed && target.guilt != null && target.guilt.IsGuilty)
            {
                return;
            }

            foreach (Pawn arrestor in GetAvailableWorkers(map))
            {
                if (!target.CanBeArrestedBy(arrestor) ||
                    !arrestor.CanReach(target, PathEndMode.OnCell, Danger.Deadly, false, false, TraverseMode.ByPawn) ||
                    !arrestor.CanReserve(target, 1, -1, null, false))
                {
                    continue;
                }

                Thing prisonerBed;
                if (!CaptureUtility.TryGetBed(arrestor, target, out prisonerBed))
                {
                    continue;
                }

                Job job = JobMaker.MakeJob(JobDefOf.Arrest, target, prisonerBed);
                job.count = 1;
                if (arrestor.jobs.TryTakeOrderedJob(job, new JobTag?(JobTag.Misc), true))
                {
                    return;
                }
            }
        }

        private static List<Pawn> GetAvailableWorkers(Map map)
        {
            return map.mapPawns.FreeColonistsSpawned
                .Where(pawn => pawn != null && pawn.Spawned && !pawn.Dead && !pawn.Downed &&
                               pawn.health.capacities.CapableOf(PawnCapacityDefOf.Manipulation))
                .ToList();
        }

        private static bool HasActiveJobTargetingPawn(Map map, JobDef jobDef, Pawn target)
        {
            foreach (Pawn pawn in map.listerThings.AllThings.OfType<Pawn>().Where(p => p.Spawned && !p.Destroyed && p.Map == map))
            {
                if (pawn.CurJobDef == jobDef && pawn.CurJob != null && pawn.CurJob.AnyTargetIs(target))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Mirrors the vanilla manual Rescue float-menu eligibility used by Lilly Bulk Actions.
        /// Allied/friendly pawns may be rescued; hostile, prisoner, slave, mech and suckling pawns are excluded.
        /// </summary>
        private static bool IsVanillaRescueTarget(Pawn target)
        {
            if (target == null || !target.Spawned || target.Dead ||
                !HealthAIUtility.WantsToBeRescued(target) ||
                target.mindState.WillJoinColonyIfRescued ||
                target.IsPrisonerOfColony || target.IsSlaveOfColony || target.IsColonyMech ||
                (target.Faction != null && target.Faction.HostileTo(Faction.OfPlayer)))
            {
                return false;
            }

            ChildcareUtility.BreastfeedFailReason? breastfeedFailReason;
            if (ChildcareUtility.CanSuckle(target, out breastfeedFailReason))
            {
                return false;
            }

            if (!HealthAIUtility.ShouldSeekMedicalRest(target) && target.ageTracker.CurLifeStage.alwaysDowned)
            {
                return false;
            }

            return target.playerSettings == null || target.playerSettings.medCare != MedicalCareCategory.NoCare;
        }
    }
}
