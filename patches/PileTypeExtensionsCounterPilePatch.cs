using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using TheSpawn.CustomNodes;

namespace TheSpawn.patches;

[HarmonyPatch(typeof(PileTypeExtensions), nameof(PileTypeExtensions.IsCombatPile))]
internal class PileTypeExtensionsCounterPilePatch
{
    [HarmonyPostfix]
    public static void Postfix(ref bool __result, PileType pileType)
    {
        if(pileType == CounterPile.Counter)
        {
            __result = true;
        }
    }
}