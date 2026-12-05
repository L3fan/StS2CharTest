using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.ValueProps;
using StS2CharTest.Actions;
using StS2CharTest.Code.Character;
using StS2CharTest.Powers;

namespace StS2CharTest.Cards.Rare;

[Pool(typeof(CharTestCardPool))]
public class Firestorm() : CharTestCard(3, CardType.Attack,
    CardRarity.Rare, TargetType.AllEnemies)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(12m, ValueProp.Move), new DynamicVar("RageSpent", 4m).WithTooltip("RAGE")];

    public override int CanonicalRageCost => 12;
    
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        int repeatsFromRageSpent = Mathf.FloorToInt(RageResource.LastRageSpent.Get(Owner) / (float) DynamicVars["RageSpent"].IntValue);
        await CommonActions.CardAttack(this, play, null, DynamicVars.Damage.IntValue, ValueProp.Move, repeatsFromRageSpent).Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["RageSpent"].UpgradeValueBy(-1);
    }
}