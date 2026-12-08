using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using TheSpawn.Actions;
using TheSpawn.Code.Character;

namespace TheSpawn.Code.Relics;

[Pool(typeof(SpawnRelicPool))]
public class SunStone() : SpawnRelic
{
    public override RelicRarity Rarity =>
        RelicRarity.Starter;
    
    public override string PackedIconPath => "res://images/spawn/relics/SunStone.png";

    protected override string BigIconPath => "res://images/spawn/relics/big/SunStone.png";

    protected override string PackedIconOutlinePath => "res://images/spawn/relics/outline/SunStone.png";

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Rage", 5).WithTooltip("RAGE")];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<Burn>()];

    public override async Task BeforeCombatStartLate()
    {
        Flash();
        await CharTestActions.GainRage(new BlockingPlayerChoiceContext(), Owner, DynamicVars["Rage"].IntValue);
    }

    public override Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side, IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        /*if (Owner.Creature.Side != side || Owner.Creature.CombatState.RoundNumber == 1)
            return;
        Flash();
        await PowerCmd.Apply<HeatPower>(Owner.Creature, 1, Owner.Creature, null);*/
        return Task.CompletedTask;
    }
    

    public override Task AfterCardGeneratedForCombat(CardModel card, Player? creator)
    {
        if (card is not Burn burnCard)
            return Task.CompletedTask;
        
        burnCard.AddKeyword(CardKeyword.Ethereal);
        return Task.CompletedTask;
    }

    
}