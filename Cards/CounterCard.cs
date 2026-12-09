using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;
using TheSpawn.Actions;
using TheSpawn.CustomNodes;

namespace TheSpawn.Cards;

public abstract class CounterCard(int cost, CardType cardType, CardRarity cardRarity, TargetType targetType) : SpawnCard(cost, cardType, cardRarity, targetType)
{
    public bool PlayedFromCounterPile = false;
    
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        //MainFile.Logger.Info("Card was played from Counter Pile: " + playedFromCounterPile);
        if (PlayedFromCounterPile)
        {
            MainFile.Logger.Info("Played from Counter Pile");
            await OnCounterPlay(choiceContext, play);
        }
        else
        {
            MainFile.Logger.Info("Played from " + Pile.Type);
            await OnHandPlay(choiceContext, play);
        }
    }

    protected virtual async Task OnCounterPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        
    }

    protected virtual async Task OnHandPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card != this)
            return;

        if (PlayedFromCounterPile)
        {
            foreach (AbstractModel model in Owner.Creature.CombatState.IterateHookListeners())
            {
                if (model is not SpawnModel charTestModel)
                    continue;
                await charTestModel.AfterCounterActivated(choiceContext, cardPlay);
            }
            PlayedFromCounterPile = false;
        }
    }

    public override Task AfterCardChangedPiles(CardModel card, PileType oldPileType, AbstractModel? clonedBy)
    {
        if (oldPileType == CounterPile.Counter)
            PlayedFromCounterPile = true;
        
        return base.AfterCardChangedPiles(card, oldPileType, clonedBy);
    }

    protected override CardLocation GetResultLocationForCardPlay()
    {
        if (!PlayedFromCounterPile)
            return new CardLocation(Owner, CounterPile.Counter, CardPilePosition.Bottom);
        return base.GetResultLocationForCardPlay();
    }
}