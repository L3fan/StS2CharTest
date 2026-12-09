using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using TheSpawn.Code.Character;
using TheSpawn.Powers;

namespace TheSpawn.Cards.Rare;

[Pool(typeof(SpawnCardPool))]
public class BoilingBlood() : CounterCard(1, CardType.Skill, CardRarity.Rare, TargetType.AllEnemies)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new EmbersVar(15)];
    public override int CanonicalRageCost => 3;

    protected override async Task OnCounterPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.Apply<EmbersPower>(choiceContext, CombatState.HittableEnemies, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["EmbersPower"].UpgradeValueBy(5);
    }
}