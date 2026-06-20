using Il2Cpp;
using UnityEngine;

namespace PreserveFoodInContainers
{
    internal static class ItemFilters
    {
        internal static bool IsRuined(GearItem gearItem)
        {
            if (gearItem == null)
                return false;

            try
            {
                return gearItem.m_CurrentHP <= 0f;
            }
            catch
            {
                return false;
            }
        }

        internal static bool IsFood(GearItem gearItem)
        {
            if (gearItem == null)
                return false;

            try
            {
                return gearItem.GetComponent<FoodItem>() != null;
            }
            catch
            {
                return false;
            }
        }

        internal static bool IsInsideContainer(GearItem gearItem)
        {
            if (gearItem == null)
                return false;

            try
            {
                if (gearItem.m_InsideContainer)
                    return true;
            }
            catch
            {
                // ignored
            }

            try
            {
                Transform parent = gearItem.transform?.parent;
                if (parent != null && parent.GetComponent<Container>() != null)
                    return true;
            }
            catch
            {
                // ignored
            }

            return false;
        }

        /// <summary>
        /// Only ruined food should bypass container despawn. Everything else keeps vanilla behavior.
        /// </summary>
        internal static bool ShouldPreserveRuinedInContainer(GearItem gearItem)
        {
            return IsRuined(gearItem) && IsFood(gearItem);
        }
    }
}
