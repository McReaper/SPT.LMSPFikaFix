using System;
using System.Reflection;
using EFT;
using EFT.InventoryLogic;
using HarmonyLib;

namespace LMSPFikaFix.Patches
{
    [HarmonyPatch]
    internal static class ItemAddedPatch
    {
        private static MethodBase TargetMethod()
        {
            return PlayerImplementation.FindHandlerMethod(nameof(IAddHandler.OnItemAdded), typeof(AddItemEventArgs));
        }

        [HarmonyPostfix]
        private static void Postfix(Player __instance, AddItemEventArgs __0)
        {
            if (__0 != null && __0.Status == CommandStatus.Succeed)
            {
                WornArmor.OnItemMoved(__instance, __0.Item, __0.To, added: true);
            }
        }
    }

    [HarmonyPatch]
    internal static class ItemRemovedPatch
    {
        private static MethodBase TargetMethod()
        {
            return PlayerImplementation.FindHandlerMethod(nameof(IRemoveHandler.OnItemRemoved), typeof(RemoveItemEventArgs));
        }

        [HarmonyPostfix]
        private static void Postfix(Player __instance, RemoveItemEventArgs __0)
        {
            if (__0 != null && __0.Status == CommandStatus.Succeed)
            {
                WornArmor.OnItemMoved(__instance, __0.Item, __0.From, added: false);
            }
        }
    }

    internal static class PlayerImplementation
    {
        internal static MethodInfo FindHandlerMethod(string shortName, Type argType)
        {
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
            foreach (MethodInfo method in typeof(Player).GetMethods(flags))
            {
                if (method.Name == shortName || method.Name.EndsWith("." + shortName) || method.Name.EndsWith("_" + shortName))
                {
                    ParameterInfo[] parameters = method.GetParameters();
                    if (parameters.Length == 1 && parameters[0].ParameterType == argType)
                    {
                        return method;
                    }
                }
            }
            throw new MissingMethodException(typeof(Player).FullName, shortName);
        }
    }
}
