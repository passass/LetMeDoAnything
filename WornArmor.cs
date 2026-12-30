// WornArmor.cs
using System;
using System.Linq;
using System.Reflection;
using EFT;
using EFT.InventoryLogic;
using HarmonyLib;

namespace LetMeDoAnything
{
    internal static class WornArmor
    {
        private static readonly PropertyInfo PreAllocatedArmorComponentsProperty =
            AccessTools.Property(typeof(Player), "_preAllocatedArmorComponents");

        private static Il2CppSystem.Collections.Generic.List<ArmorComponent> GetCache(Player player)
        {
            return (Il2CppSystem.Collections.Generic.List<ArmorComponent>)PreAllocatedArmorComponentsProperty.GetValue(player);
        }

        internal static void OnItemMoved(Player player, Item item, ItemAddress location, bool added)
        {
            try
            {
                if (player == null || item == null || location == null)
                    return;

                InventoryEquipment equipment = player.InventoryController?.Inventory?.Equipment;
                if (equipment == null || !IsInsideArmorSlot(equipment, location))
                    return;

                if (!item.GetItemComponentsInChildren<ArmorComponent>().Any())
                    return;

                var worn = GetCache(player);
                worn.Clear();
                player.Inventory.GetPutOnArmorsNonAlloc(worn);
                player.RecalculateEquipmentParams();

                Plugin.LogSource?.LogInfo(
                    $"{player.Profile?.Nickname}: {item.LocalizedShortName()} {(added ? "put in" : "taken out of")} " +
                    $"{Where(location)}, worn armor is now: {Describe(worn)}");
            }
            catch (Exception ex)
            {
                Plugin.LogSource?.LogError($"Could not refresh worn armor after moving {item?.LocalizedShortName()}: {ex}");
            }
        }

        private static bool IsInsideArmorSlot(InventoryEquipment equipment, ItemAddress location)
        {
            foreach (ItemAddress address in location.GetAllParentLocations(onlyMerged: true))
            {
                foreach (EquipmentSlot slotName in Inventory.ArmorSlots)
                {
                    var slot = equipment.GetSlot(slotName);
                    if (address.Container is Il2CppSystem.Object containerObj && slot is Il2CppSystem.Object slotObj)
                    {
                        if (Il2CppSystem.Object.ReferenceEquals(containerObj, slotObj))
                            return true;
                    }
                }
            }

            return false;
        }

        private static string Where(ItemAddress location)
        {
            IContainer container = location.Container;
            if (container?.ParentItem is InventoryEquipment)
                return $"the {container.ID} slot";

            return $"{container?.ParentItem?.LocalizedShortName()} ({container?.ID})";
        }

        private static string Describe(Il2CppSystem.Collections.Generic.List<ArmorComponent> worn)
        {
            if (worn.Count == 0)
                return "none";

            var parts = new System.Collections.Generic.List<string>();
            for (int i = 0; i < worn.Count; i++)
            {
                var armor = worn[i];
                parts.Add($"{armor.Item.LocalizedShortName()} (class {armor.ArmorClass}, " +
                          $"{armor.Repairable.Durability:0.#}/{armor.Repairable.MaxDurability:0.#})");
            }

            return string.Join(", ", parts);
        }
    }
}