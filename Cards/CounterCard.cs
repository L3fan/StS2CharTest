using BaseLib.Extensions;
using BaseLib.Patches.Localization;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using TheSpawn.Actions;
using TheSpawn.CustomNodes;

namespace TheSpawn.Cards;

public abstract class CounterCard(int cost, CardType cardType, CardRarity cardRarity, TargetType targetType) : SpawnCard(cost, cardType, cardRarity, targetType)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [CounterCardHoverTip()];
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

    public IHoverTip CounterCardHoverTip()
    {
        string locTable = "static_hover_tips";
        string key = "COUNTER";
        LocString title = new LocString(locTable, LocString.Exists(locTable, key + ".smartTitle") ? key + ".smartTitle" : key + ".title");
        LocString description = new LocString(locTable, LocString.Exists(locTable, key + ".smartDescription") ? key + ".smartDescription" : key + ".description");
        return (IHoverTip) new HoverTip(title, description);
    }
}