using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using TheSpawn.Code.Character;
using TheSpawn.Powers;

namespace TheSpawn.Cards.Rare;

[Pool(typeof(SpawnCardPool))]
public class HellfireForm() : SpawnCard(2, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<HellfireFormPower>(5).WithTooltip("EMBERS")];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.ApplySelf<HellfireFormPower>(choiceContext, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["HellfireFormPower"].UpgradeValueBy(2);
    }
}