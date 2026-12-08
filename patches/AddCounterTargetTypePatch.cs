using BaseLib.Patches.Features;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using TheSpawn.CustomNodes;

namespace TheSpawn.patches;

[HarmonyPatch(typeof(ModelDb), "Init")]
internal static class AddCounterTargetTypePatch
{
    [HarmonyPostfix]
    private static void RegisterTargetTypes()
    {
        CustomTargetType.RegisterSingleTargetType(CounterPile.CounterTarget, (creature, player) =>
        {
            return true;
        });
    }
}