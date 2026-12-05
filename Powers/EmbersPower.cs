using BaseLib.Abstracts;
using BaseLib.Utils;
using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.ValueProps;
using StS2CharTest.Code.Relics;

namespace StS2CharTest.Powers;

public class EmbersPower : CharTestPowerModel
{
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public int amountWhenAttackStarted = 0;


    public override Task BeforeAttack(AttackCommand command)
    {
        amountWhenAttackStarted = Amount;
        return Task.CompletedTask;
    }

    public override async Task AfterAttack(PlayerChoiceContext choiceContext, AttackCommand command)
    {
        if (!AttackWasMadeAgainstOwner(command) || command.ModelSource != null && !(command.ModelSource is CardModel))
            return;

        foreach (Creature hittableEnemy in CombatState.HittableEnemies)
        {
            //vfx goes here
        }

        await CreatureCmd.Damage(choiceContext, CombatState.HittableEnemies, amountWhenAttackStarted, ValueProp.Unpowered, command.Attacker);
        await PowerCmd.ModifyAmount(choiceContext, this, -amountWhenAttackStarted, (Creature) null, (CardModel) null);
    }
    
    private bool AttackWasMadeAgainstOwner(AttackCommand command)
    {
        bool attackWasMadeAgainstOwner = false;
        foreach (List<DamageResult> damageResults in command.Results)
        {
            if (attackWasMadeAgainstOwner)
                continue;
            foreach (DamageResult damageResult in damageResults)
            {
                if (attackWasMadeAgainstOwner)
                    continue;
                MainFile.Logger.Info("Attack Made against " + damageResult.Receiver);
                if (damageResult.Receiver == Owner)
                    attackWasMadeAgainstOwner = true;
            }
        }
        
        MainFile.Logger.Info("Attack was made against Owner of Embers: " + attackWasMadeAgainstOwner);

        return attackWasMadeAgainstOwner;
    }
}