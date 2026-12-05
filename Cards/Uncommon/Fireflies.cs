using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using StS2CharTest.Code.Character;
using StS2CharTest.Powers;

namespace StS2CharTest.Cards.Uncommon;

[Pool(typeof(CharTestCardPool))]
public class Fireflies() : CharTestCard(1, CardType.Skill,
    CardRarity.Uncommon, TargetType.AllEnemies)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new EmbersVar(3m).WithTooltip("RAGE_COUNT")];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    public override int CanonicalRageCost => 4;

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        int additionalEmbers = RageResource.LastRageSpent.Get(Owner);
        if (IsUpgraded)
            additionalEmbers *= 2;
        foreach(Creature hittableEnemies in CombatState.HittableEnemies)
            await CommonActions.Apply<EmbersPower>(choiceContext, hittableEnemies, this, DynamicVars["EmbersPower"].IntValue + additionalEmbers);
    }

    protected override void OnUpgrade()
    {
        
    }
}