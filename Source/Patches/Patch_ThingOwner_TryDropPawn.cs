using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using Verse;

namespace Lilly.PawnReleaseOrders.Patches
{
    /// <summary>
    /// Detects pawns successfully dropped from ThingOwners whose spawned parent is a Building.
    /// TryDropAll routes individual items through this overload, so opening/deconstructing a
    /// casket-like holder is covered without watching unrelated pawn spawns.
    /// </summary>
    [HarmonyPatch]
    internal static class Patch_ThingOwner_TryDropPawn
    {
        private sealed class DropState
        {
            public Pawn Pawn;
            public Map Map;
        }

        private static IEnumerable<MethodBase> TargetMethods()
        {
            Type thingByRef = typeof(Thing).MakeByRefType();
            Type[] baseParameters =
            {
                typeof(Thing), typeof(IntVec3), typeof(Map), typeof(ThingPlaceMode),
                thingByRef, typeof(Action<Thing, int>), typeof(Predicate<IntVec3>)
            };

            // RimWorld 1.7 adds the playDropSound argument to this overload.
            Type[] parametersWithSound =
            {
                typeof(Thing), typeof(IntVec3), typeof(Map), typeof(ThingPlaceMode),
                thingByRef, typeof(Action<Thing, int>), typeof(Predicate<IntVec3>), typeof(bool)
            };

            // Keep the previous signature as a fallback for adjacent game builds.
            MethodInfo dropWholeThing = AccessTools.Method(typeof(ThingOwner), "TryDrop", baseParameters);
            MethodInfo dropWholeThingWithSound = AccessTools.Method(typeof(ThingOwner), "TryDrop", parametersWithSound);

            MethodInfo dropCount = AccessTools.Method(
                typeof(ThingOwner),
                "TryDrop",
                new[]
                {
                    typeof(Thing), typeof(IntVec3), typeof(Map), typeof(ThingPlaceMode),
                    typeof(int), thingByRef, typeof(Action<Thing, int>), typeof(Predicate<IntVec3>)
                });

            if (dropWholeThingWithSound != null)
            {
                yield return dropWholeThingWithSound;
            }

            if (dropWholeThing != null)
            {
                yield return dropWholeThing;
            }

            if (dropCount != null)
            {
                yield return dropCount;
            }
        }

        private static void Prefix(ThingOwner __instance, object[] __args, out DropState __state)
        {
            __state = null;
            if (__instance == null || __args == null || __args.Length < 3)
            {
                return;
            }

            Pawn pawn = __args[0] as Pawn;
            Map map = __args[2] as Map;
            if (pawn == null || map == null || __instance.Owner == null)
            {
                return;
            }

            // Only buildings count as release structures. Pawn inventories, caravans and
            // other non-building holders are intentionally ignored.
            Building sourceBuilding = ThingOwnerUtility.SpawnedParentOrMe(__instance.Owner) as Building;
            if (sourceBuilding == null || !sourceBuilding.Spawned || sourceBuilding.Map != map)
            {
                return;
            }

            __state = new DropState { Pawn = pawn, Map = map };
        }

        private static void Postfix(bool __result, DropState __state)
        {
            if (!__result || __state == null)
            {
                return;
            }

            Pawn pawn = __state.Pawn;
            if (pawn == null || pawn.Destroyed || pawn.Dead || !pawn.Spawned || pawn.Map != __state.Map)
            {
                return;
            }

            ReleasedPawnOrderUtility.HandleReleasedPawn(pawn, __state.Map);
        }
    }
}
