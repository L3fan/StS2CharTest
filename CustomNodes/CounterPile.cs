using BaseLib.Abstracts;
using BaseLib.Cards.Variables;
using BaseLib.Patches.Content;
using BaseLib.Utils;
using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using TheSpawn.Code.Character;

namespace TheSpawn.CustomNodes;

public class CounterPile : CustomPile
{
    [CustomEnum] 
    public static PileType Counter;

    [CustomEnum] 
    public static AutoPlayType CounterPlay;
    
    [CustomEnum]
    public static TargetType CounterTarget;

    public event Action CounterCardPlayed;

    public Vector2 localTargetPosition = new Vector2(800, 525);
    
    public bool IsCombatPile => true;

    private CardModel? _currentlyPlayedCard;

    public CounterPile() : base(Counter)
    {
        
    }

    public override bool CardShouldBeVisible(CardModel card)
    {
        return false;
    }

    public override Vector2 GetTargetPosition(CardModel model, Vector2 size)
    {
        Player player = model.Owner;
        NCreature? creature = NCombatRoom.Instance?.GetCreatureNode(player.Creature);
        if(creature == null)
            return Vector2.Zero;
        return localTargetPosition;
    }
    
    public void AddInternal(CardModel card, int index = -1, bool silent = false)
    {
        //MainFile.Logger.Info("Adding Counter Pile");
        base.AddInternal(card);
    }
    

    public async Task PlayerWasAttacked(Creature? dealer, CardModel? cardSource)
    {
        if (dealer == null)
            return;
		await TriggerMostRecentCardInPile(dealer, cardSource);
    }

    public async Task TriggerMostRecentCardInPile(Creature? dealer, CardModel? cardSource)
    {
        if (Cards == null)
            return;
        if (Cards.Count <= 0)
            return;

        CardModel cardToPlay = Cards.First();
        if (_currentlyPlayedCard == cardToPlay)
        {
            if (Cards.Count == 1)
                return;
            cardToPlay = Cards[1];
        }
        else
        {
            _currentlyPlayedCard = cardToPlay;
        }

        string message = "Player took damage from ";
        if (cardSource != null)
            message += cardSource.Title;
        else if(dealer != null)
            message += dealer.Name + "'s attack";
        message += ", triggering " + cardToPlay.Title + " currently in " + cardToPlay.Pile.GetType();
        MainFile.Logger.Info(message);
        
        InvokeCounterCardPlayed();
        Player player = cardToPlay.Owner;
        ICombatState combatState = player.Creature.CombatState;
        if (dealer == null || dealer == player.Creature)
        {
            List<Creature> validTargets = combatState.GetOpponentsOf(player.Creature).Where<Creature>((Func<Creature, bool>) (c => c.IsAlive)).ToList<Creature>();
            string s = "Targets:\n";
            foreach (Creature target in validTargets)
                s += target.Name + ", ";
            MainFile.Logger.Info(s);
            dealer = player.RunState.Rng.CombatTargets.NextItem<Creature>((IEnumerable<Creature>) validTargets);
        }
        await CardCmd.AutoPlay(new BlockingPlayerChoiceContext(), cardToPlay, dealer, CounterPlay);
        _currentlyPlayedCard = null;
    }

    public void InvokeCounterCardPlayed()
    {
        CounterCardPlayed?.Invoke();
    }
}