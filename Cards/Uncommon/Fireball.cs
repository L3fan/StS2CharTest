using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using TheSpawn.Code.Character;

namespace TheSpawn.Cards.Uncommon;

[Pool(typeof(SpawnCardPool))]
public class Fireball() : SpawnCard(2, CardType.Attack, CardRarity.Uncommon, TargetType.AllEnemies)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => 
        [
            new CalculationBaseVar(0).WithTooltip("RAGE"), 
            new ExtraDamageVar(4),
            new CalculatedDamageVar(ValueProp.Move).WithMultiplier((card, _) => RageResource.LastRageSpent.Get(card.Owner))
        ];
    public override int CanonicalRageCost => 10;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.CardAttack(this, cardPlay).Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.ExtraDamage.UpgradeValueBy(1);
    }
}