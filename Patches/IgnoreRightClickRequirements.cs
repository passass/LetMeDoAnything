using System;
using System.Linq;
using System.Reflection;
using EFT;
using EFT.InventoryLogic;
using EFT.UI;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace LetMeDoAnything.Patches
{
    internal class IgnoreRightClickRequirements : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return typeof(ItemUiContext).GetMethod(
                nameof(ItemUiContext.ShowContextMenu),
                new[] { typeof(ItemContext), typeof(Vector2) });
        }

        [PatchPrefix]
        private static bool PatchPrefix(ItemUiContext __instance, ItemContext itemContext, Vector2 position)
        {
            var interactions = __instance.GetItemContextInteractions(itemContext);
            if (interactions == null)
                return false;

            __instance._currentContextInteractions = interactions;

            if (interactions.AllInteractions.Contains(EItemInfoButton.AddOffer))
            {
                var session = __instance.Session;
                if (session != null)
                {
                    var ragFair = session.RagFair;
                    if (ragFair != null && ragFair.Available)
                    {
                        int myOffersCount = ragFair.MyOffersCount;
                        int maxOffersCount = ragFair.MaxOffersCount;
                        string value = string.Format(
                            "AddOfferButton{0}/{1}".Localized(null),
                            myOffersCount,
                            maxOffersCount);

                        __instance._contextMenuCustomNames[EItemInfoButton.AddOffer] = value;
                    }
                }
            }

            __instance.ContextMenu.ShowMenu<EItemInfoButton>(
                position,
                interactions,
                __instance._contextMenuCustomNames,
                null,
                itemContext.Item);

            return false;
        }
    }
}