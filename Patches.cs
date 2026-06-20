using HarmonyLib;
using Il2Cpp;
using UnityEngine;

namespace PreserveFoodInContainers
{
    /// <summary>
    /// Blocks destruction-driven removal of ruined food from containers.
    /// </summary>
    [HarmonyPatch(typeof(Container), nameof(Container.RemoveGear), new[] { typeof(GearItem), typeof(bool) })]
    internal static class PatchContainerRemoveGear
    {
        private static bool Prefix(GearItem gi, bool toInventory)
        {
            if (gi == null || toInventory)
                return true;

            if (ItemFilters.ShouldPreserveRuinedInContainer(gi))
                return false;

            return true;
        }
    }

    /// <summary>
    /// Blocks deferred destruction when ruined food is still in a container.
    /// </summary>
    [HarmonyPatch(typeof(GearManager), nameof(GearManager.DestroyNextUpdate))]
    internal static class PatchGearManagerDestroyNextUpdate
    {
        private static bool Prefix(GearItem gearItem, bool value)
        {
            if (gearItem == null)
                return true;

            if (ItemFilters.IsInsideContainer(gearItem) && ItemFilters.ShouldPreserveRuinedInContainer(gearItem))
                return false;

            return true;
        }
    }

    /// <summary>
    /// Last line of defense for ruined food inside containers.
    /// </summary>
    [HarmonyPatch(typeof(GearManager), nameof(GearManager.DestroyGearObject), new[] { typeof(GearItem) })]
    internal static class PatchGearManagerDestroyGearObject
    {
        private static bool Prefix(GearItem gi)
        {
            if (gi == null)
                return true;

            if (ItemFilters.IsInsideContainer(gi) && ItemFilters.ShouldPreserveRuinedInContainer(gi))
                return false;

            return true;
        }
    }
}
