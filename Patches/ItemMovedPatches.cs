using System;
using System.Reflection;
using EFT;
using EFT.InventoryLogic;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace LetMeDoAnything.Patches
{
    internal class ItemAddedPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return PlayerImplementation.Of(
                typeof(IAddHandler),
                nameof(IAddHandler.OnItemAdded),
                new[] { typeof(AddItemEventArgs) });
        }

        [PatchPostfix]
        private static void Postfix(Player __instance, AddItemEventArgs __0)
        {
            if (__0.Status == CommandStatus.Succeed)
            {
                WornArmor.OnItemMoved(__instance, __0.Item, __0.To, added: true);
            }
        }
    }

    internal class ItemRemovedPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return PlayerImplementation.Of(
                typeof(IRemoveHandler),
                nameof(IRemoveHandler.OnItemRemoved),
                new[] { typeof(RemoveItemEventArgs) });
        }

        [PatchPostfix]
        private static void Postfix(Player __instance, RemoveItemEventArgs __0)
        {
            if (__0.Status == CommandStatus.Succeed)
            {
                WornArmor.OnItemMoved(__instance, __0.Item, __0.From, added: false);
            }
        }
    }

    internal static class PlayerImplementation
    {
        internal static MethodInfo Of(Type interfaceType, string methodName, Type[] parameters)
        {
            string[] candidates =
            {
                $"{interfaceType.FullName}.{methodName}",
                $"{interfaceType.Name}.{methodName}",
                methodName
            };

            foreach (string candidate in candidates)
            {
                MethodInfo method = AccessTools.Method(typeof(Player), candidate, parameters);
                if (method != null)
                    return method;
            }

            try
            {
                InterfaceMapping map = typeof(Player).GetInterfaceMap(interfaceType);
                for (int i = 0; i < map.InterfaceMethods.Length; i++)
                {
                    if (map.InterfaceMethods[i].Name == methodName)
                        return map.TargetMethods[i];
                }
            }
            catch
            {
            }

            throw new MissingMethodException(typeof(Player).FullName, interfaceType.Name + "." + methodName);
        }
    }
}