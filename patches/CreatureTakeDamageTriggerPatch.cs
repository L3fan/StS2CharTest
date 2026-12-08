using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Nodes.Combat;
using TheSpawn.Cards;
using TheSpawn.CustomNodes;

namespace TheSpawn.patches;

[HarmonyPatch(typeof(Hook), nameof(Hook.AfterDamageReceived))]
internal class CreatureTakeDamageTriggerPatch
{
    [HarmonyPostfix]
    public static async Task Postfix(Task __result, Creature target, Creature? dealer)
    {
        await __result;
        if (!target.IsPlayer)
            return;
        Player player = target.Player;
        CounterPile counterPile = CardPile.Get(CounterPile.Counter, player) as CounterPile;
        await counterPile.PlayerWasAttacked(dealer);
        
        //if(RageResource._rageCounter.Get())
    }
}