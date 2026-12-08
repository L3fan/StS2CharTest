using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using TheSpawn.Actions;
using TheSpawn.Code.Character;
using TheSpawn.Powers;

namespace TheSpawn.Cards.Common;

[Pool(typeof(SpawnCardPool))]
public class HotNails() : SpawnCard(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
{
    public override int CanonicalRageCost => 2;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(8, ValueProp.Move), new EmbersVar(4)];
    protected override HashSet<CardTag> CanonicalTags => [Spawn.Nails];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {  
        await CommonActions.CardAttack(this, play).Execute(choiceContext);
        await CommonActions.Apply<EmbersPower>(choiceContext, this, play);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3);
        DynamicVars["EmbersPower"].UpgradeValueBy(2);
    }
}