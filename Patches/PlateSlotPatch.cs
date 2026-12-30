using System.Linq;
using System.Reflection;
using EFT;
using EFT.InventoryLogic;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace LetMeDoAnything.Patches
{
    internal class PlateSlotPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(
                typeof(InventoryExtension),
                nameof(InventoryExtension.IsItemEquipped),
                new[] { typeof(InventoryController), typeof(Item) });
        }

        [PatchPrefix]
        private static bool Prefix(InventoryController inventoryController, Item item, ref bool __result)
        {
            if (item is CompoundItem compoundItem && compoundItem.AllSlots.Any(s => s is ArmorSlot))
            {
                __result = false;
                return false;
            }

            return true;
        }
    }
}