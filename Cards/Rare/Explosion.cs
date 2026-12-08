using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using StS2CharTest.Code.Character;

namespace StS2CharTest.Cards.Rare;

[Pool(typeof(CharTestCardPool))]
public class Explosion() : CharTestCard(-1, CardType.Attack, CardRarity.Rare, TargetType.AllEnemies)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [];
    public override int CanonicalRageCost => -1;
    public override bool HasRageCostX => true;
    protected override bool HasEnergyCostX => true;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int damage = ResolveRageXValue();
        int repeat = ResolveEnergyXValue() + (IsUpgraded ? 1 : 0);

        await CommonActions.CardAttack(this, cardPlay, cardPlay.Target, damage, ValueProp.Move, repeat).Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        
    }
}