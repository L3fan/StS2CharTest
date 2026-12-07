using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace StS2CharTest.Powers;

public class FuelingFuryPower : CharTestPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterRageSpent(int amount, Player spender, PlayerChoiceContext choiceContext)
    {
        await CommonActions.Draw(null, choiceContext);
    }
}