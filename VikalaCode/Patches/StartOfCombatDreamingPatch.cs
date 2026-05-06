using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using Vikala.VikalaCode.Character;

namespace Vikala.VikalaCode.Patches;

[HarmonyPatch(typeof(CombatManager), nameof(CombatManager.SetUpCombat))]
public static class StartOfCombatDreamingPatch
{
    public static void Postfix(CombatState state, CombatManager __instance)
    {
        Console.Out.WriteLine("StartOfCombatDreamingPatch.Postfix");
        foreach (var player in state.Players)
        {
            Dreaming.ResetDreamPile(player);
        }
    }
}