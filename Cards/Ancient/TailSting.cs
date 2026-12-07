using StS2CharTest.Code.Character;
using StS2CharTest.CustomNodes;
using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Potions;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;
using MegaCrit.Sts2.Core.ValueProps;

namespace StS2CharTest.Cards.Ancient;

[Pool(typeof(CharTestCardPool))]
public class TailSting() : CounterCard(1, CardType.Attack,
    CardRarity.Ancient, CounterPile.CounterTarget)
{
    public override int CanonicalRageCost => 2;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(10m, ValueProp.Move).WithTooltip("COUNTER"),
        new BlockVar(6m, ValueProp.Move).WithTooltip("RAGE_COUNT")
    ];

    protected override async Task OnHandPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        await CommonActions.CardBlock(this, play);
    }

    protected override async Task OnCounterPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.CardAttack(this, play.Target).Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        
    }

    public override decimal ModifyDamageMultiplicative(Creature? target, decimal amount, ValueProp props,
        Creature? dealer,
        CardModel? cardSource, CardPlay? cardPlay)
    {
        if (cardSource != this || (Pile.Type != CounterPile.Counter && Pile.Type != PileType.Play))
            return 1M;
        decimal multiplier = IsUpgraded ? 3M : 2M;
        return LostHpInLastAttack(dealer) ? 1M : multiplier;
    }

    private static bool LostHpInLastAttack(Creature creature)
    {
        IEnumerable<CombatHistoryEntry> entires = CombatManager.Instance.History.Entries;
        if (!entires.Any())
            return false;
        if (!entires.OfType<DamageReceivedEntry>().Any())
            return false;
        DamageReceivedEntry lastDamageReceived = CombatManager.Instance.History.Entries.OfType<DamageReceivedEntry>()
            .Last<DamageReceivedEntry>();
        if (lastDamageReceived == null)
            return false;
        return lastDamageReceived.Result.UnblockedDamage > 0;
    }
}