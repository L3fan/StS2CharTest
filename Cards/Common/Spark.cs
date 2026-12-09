using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using TheSpawn.Code.Character;

namespace TheSpawn.Cards.Common;

[Pool(typeof(SpawnCardPool))]
public class Spark() : SpawnCard(0, CardType.Skill,
    CardRarity.Common, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new EnergyVar(1), new DynamicVar("RageToEnergy", 3).WithTooltip("RAGE")];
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