using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using TheSpawn.Actions;
using TheSpawn.Code.Character;

namespace TheSpawn.Cards.Common;

[Pool(typeof(SpawnCardPool))]
public class CoolOff() : SpawnCard(1, CardType.Skill,
    CardRarity.Common, TargetType.Self)
{
    public override int CanonicalRageCost => 3;
    protected override IEnumerable<DynamicVar> CanonicalVars => 
        [
            new CalculationBaseVar(4m).WithTooltip("RAGE_COUNT"),
            new CalculationExtraVar(2m),
            new CalculatedBlockVar(ValueProp.Move).WithMultiplier((Func<CardModel, Creature?, Decimal>)((model, creature) => RageResource.LastRageSpent.Get(model.Owner)))
        ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.CardBlock(this, play);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.CalculationBase.UpgradeValueBy(3m);
    }
}