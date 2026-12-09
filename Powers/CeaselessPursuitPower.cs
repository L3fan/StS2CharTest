using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace TheSpawn.Powers;

public class CeaselessPursuitPower : SpawnPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterPlayerTurnStartEarly(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != this.Owner.Player)
            return;
        int cardsExhausted = 0;
        foreach (CardModel card in await CardSelectCmd.FromHand(choiceContext, player, new CardSelectorPrefs(CardSelectorPrefs.ExhaustSelectionPrompt, Amount), (Func<CardModel, bool>)
                     ((card) => card.Type == CardType.Status), (AbstractModel) this))
        {
            CardPileAddResult? nullable = await CardCmd.Exhaust(choiceContext, card);
            cardsExhausted++;
        }

        if (cardsExhausted > 0)
            await CardPileCmd.Draw(choiceContext, cardsExhausted, player);
    }
}