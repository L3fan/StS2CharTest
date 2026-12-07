using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.ValueProps;
using StS2CharTest.Actions;
using StS2CharTest.Cards;

namespace StS2CharTest.Powers;

public class ObsidianSkinPower : CharTestPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    private bool _usedThisTurn = true;
    
    public bool UsedThisTurn
    {
        get => this._usedThisTurn;
        private set
        {
            if (this._usedThisTurn == value)
                return;
            this.AssertMutable();
            this._usedThisTurn = value;
        }
    }

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        UsedThisTurn = false;
    }

    public override async Task AfterRageSpent(int amount, Player spender, PlayerChoiceContext choiceContext)
    {
        Flash();
        
        UsedThisTurn = true;
        await CreatureCmd.GainBlock(Owner, Amount * amount, ValueProp.Unpowered, null);
    }
}