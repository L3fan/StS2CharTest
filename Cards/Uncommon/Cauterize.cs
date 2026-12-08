using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using TheSpawn.Actions;
using TheSpawn.Code.Character;
using TheSpawn.Powers;

namespace TheSpawn.Cards.Common;

[Pool(typeof(SpawnCardPool))]
public class Cauterize() : CounterCard(1, CardType.Skill,
    CardRarity.Uncommon, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { CardKeyword.Exhaust };

    protected override IEnumerable<DynamicVar> CanonicalVars => 
    [
        new RageVar(7m).WithTooltip("RAGE")
    ];

    protected override async Task OnCounterPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CharTestActions.GainRage(choiceContext, Owner, DynamicVars["Rage"].IntValue);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Rage"].UpgradeValueBy(2m);
    }
}