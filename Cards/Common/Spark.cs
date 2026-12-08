using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using StS2CharTest.Code.Character;

namespace StS2CharTest.Cards.Common;

[Pool(typeof(CharTestCardPool))]
public class Spark() : CharTestCard(0, CardType.Skill,
    CardRarity.Common, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new EnergyVar(1), new DynamicVar("RageToEnergy", 3)];
    public override int CanonicalRageCost => 6;

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        int energyToGain =
            (int)Math.Floor(RageResource.LastRageSpent.Get(Owner) / DynamicVars["RageToEnergy"].BaseValue);
        await PlayerCmd.GainEnergy(energyToGain, Owner.Creature.Player);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["RageToEnergy"].UpgradeValueBy(-1);
    }
}