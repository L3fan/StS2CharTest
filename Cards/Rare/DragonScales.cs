using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using TheSpawn.Code.Character;
using TheSpawn.Powers;

namespace TheSpawn.Cards.Rare;

[Pool(typeof(SpawnCardPool))]
public class DragonScales() : SpawnCard(1,
    CardType.Power, CardRarity.Rare,
    TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<DragonScalesPower>(3).WithTooltip("COUNTER")];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.ApplySelf<DragonScalesPower>(choiceContext, this, DynamicVars["DragonScalesPower"].IntValue);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["DragonScalesPower"].UpgradeValueBy(1);
    }
}