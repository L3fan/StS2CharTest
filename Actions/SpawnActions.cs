using BaseLib.Utils;
using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using TheSpawn.Cards;
using TheSpawn.Code.Character;
using TheSpawn.CustomNodes;
using TheSpawn.Powers;

namespace TheSpawn.Actions;

public static class SpawnActions
{
    public static async Task GainRage(PlayerChoiceContext choiceContext, CardModel card)
    {
        await GainRage(choiceContext, card.Owner, card.DynamicVars["Rage"].IntValue);
    }
    
    public static async Task GainRage(PlayerChoiceContext choiceContext, Creature target, int amount)
    {
        if (!target.IsPlayer)
            return;
        await GainRage(choiceContext, target.Player, amount);
    }
    public static async Task GainRage(PlayerChoiceContext choiceContext, Player target, decimal amount)
    {
        if (amount <= 0)
            return;
        Player player = target;
        Creature creature = target.Creature;
        decimal currentRage = RageResource.Amount.Get(creature.CombatState);
        decimal setToAmount = currentRage + amount;

        if (currentRage + amount > RageResource.MaxAmount.Get(creature.CombatState))
        {
            setToAmount = RageResource.MaxAmount.Get(creature.CombatState);
        }
        
        RageResource.Amount.Set(creature.CombatState, setToAmount);
        Action<int, int> rageChanged = RageResource.RageChanged.Get(creature.CombatState);
        rageChanged.Invoke((int)currentRage, (int)setToAmount);

        ICombatState combatState = target.Creature.CombatState;
        if (combatState == null)
            return;
        foreach (AbstractModel model in combatState.IterateHookListeners())
        {
            MainFile.Logger.Info("Is " + model.GetType() + " is CharTestModel? " + (model is SpawnModel));
            if (model is SpawnModel)
            {
                SpawnModel spawnModel = model as SpawnModel;
                await spawnModel.AfterRageGained(choiceContext, (int)amount, player);
            }
        }
    }

    public static async Task SpendRage(Creature target, decimal amount)
    {
        if (!target.IsPlayer || amount <= 0)
            return;
        Player player = target.Player;
        decimal currentRage = RageResource.Amount.Get(target.CombatState);
        decimal setToAmount = (decimal)Mathf.Max((float)(currentRage - amount), 0);
        
        RageResource.Amount.Set(target.CombatState, setToAmount);
        Action<int, int> rageChanged = RageResource.RageChanged.Get(target.CombatState);
        rageChanged.Invoke((int)currentRage, (int)setToAmount);
    }

    public static async Task AddToCounterPile(CardModel[] cards, Creature source, AbstractModel? clonedBy = null)
    {
        foreach (CardModel card in cards)
        {
            CardPileCmd.Add(card, CounterPile.Counter, clonedBy: clonedBy);
        }
    }
}