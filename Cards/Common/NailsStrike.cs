using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using TheSpawn.Code.Character;

namespace TheSpawn.Cards.Common;

[Pool(typeof(SpawnCardPool))]
public class NailsStrike() : SpawnCard(1, CardType.Attack,
    CardRarity.Common, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => 
        [
            new DamageVar(5m, ValueProp.Move),
            new RepeatVar(1).WithTooltip("RAGE")
        ];

    public override int CanonicalRageCost => 2;

    protected override HashSet<CardTag> CanonicalTags => [CardTag.Strike, Spawn.Nails];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        int repeats = 0;
        int LastRageSpent = RageResource.LastRageSpent.Get(Owner);
        if (LastRageSpent > 0)
        {
            repeats = DynamicVars.Repeat.IntValue;
            if (IsUpgraded)
                repeats *= LastRageSpent;
        }

        await CommonActions.CardAttack(this, play, 1 + repeats).Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
    }
}