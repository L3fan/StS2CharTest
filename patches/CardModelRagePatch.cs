using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using TheSpawn.Cards;

namespace TheSpawn.patches;

[HarmonyPatch(typeof(CardModel))]
internal class CardModelRagePatch
{
    [HarmonyPostfix, HarmonyPatch(nameof(CardModel.SetToFreeThisTurn))]
    public static void FreeRageThisTurn(ref CardModel __instance)
    {
        if(__instance.GetType().IsSubclassOf(typeof(SpawnCard)))
            ((SpawnCard)__instance).SetRageCostThisTurn(0);
    }
    
    [HarmonyPostfix, HarmonyPatch(nameof(CardModel.SetToFreeThisCombat))]
    public static void FreeRageThisCombat(ref CardModel __instance)
    {
        if(__instance.GetType().IsSubclassOf(typeof(SpawnCard)))
            ((SpawnCard)__instance).SetRageCostThisCombat(0);
    }

    [HarmonyPrefix, HarmonyPatch(nameof(CardModel.EndOfTurnCleanup))]
    public static void EndOfTurnCleanupPatch(ref CardModel __instance)
    {
        if (__instance.GetType().IsSubclassOf(typeof(SpawnCard)))
        { 
            SpawnCard spawnCard =  (SpawnCard)__instance;
            spawnCard.EndOfTurnCleanupRage();
        }
    }

    [HarmonyPrefix, HarmonyPatch(nameof(CardModel.SpendResources))]
    public static void SpendResourcesRagePatch(ref CardModel __instance)
    {
        if (__instance.GetType().IsSubclassOf(typeof(SpawnCard)))
        {
            SpawnCard spawnCard = (SpawnCard)__instance;
            int rageToSpend = Math.Max(0, spawnCard.GetRageCostWithModifiers());
            spawnCard.SpendRage(rageToSpend);
        }
    }

    [HarmonyPostfix, HarmonyPatch(nameof(CardModel.OnPlayWrapper))]
    public static void OnPlayWrapperRagePatch(ref CardModel __instance)
    {
        if (__instance.GetType().IsSubclassOf(typeof(SpawnCard)))
        {
            SpawnCard spawnCard = (SpawnCard)__instance;
            spawnCard.ResetTempRageCost();
        }
    }


    [HarmonyPostfix, HarmonyPatch(nameof(CardModel.FinalizeUpgradeInternal))]
    public static void FinalizeUpgradeInternalRagePatch(ref CardModel __instance)
    {
        if (__instance.GetType().IsSubclassOf(typeof(SpawnCard)))
        {
            SpawnCard spawnCard = (SpawnCard)__instance;
            spawnCard.SetRageCostWasJustUpgraded(false);
        }
    }

    [HarmonyPrefix, HarmonyPatch(nameof(CardModel.DowngradeInternal))]
    public static void DowngradeInternalRagePatch(ref CardModel __instance)
    {
        if (__instance.GetType().IsSubclassOf(typeof(SpawnCard)))
        {
            CardModel mutable = ModelDb.GetById<CardModel>(__instance.Id).ToMutable();
            SpawnCard spawnCard = (SpawnCard)mutable;
            spawnCard.DowngradeRageCost(spawnCard);
        }
    }
}