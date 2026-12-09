
using BaseLib.Abstracts;
using BaseLib.Extensions;
using Godot;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using TheSpawn.Cards;

namespace TheSpawn.Powers;

public abstract class SpawnPowerModel : CustomPowerModel, SpawnModel
{
    public override string CustomPackedIconPath => GetIconPath("res://images/spawn/powers/" + Id.Entry.RemovePrefix().ToLowerInvariant() + ".png");
    public override string CustomBigIconPath => GetIconPath("res://images/spawn/powers/big/" + Id.Entry.RemovePrefix().ToLowerInvariant() + ".png");
    
    public string GetIconPath(string path)
    {
        if (ResourceLoader.Exists(path))
            return path;
        return ImageHelper.GetImagePath("powers/missing_power.png");
    }

    public virtual Task OnBlaze(bool triggerEffects = true)
    {
        return Task.CompletedTask;
    }
    
    public virtual Task AfterRageSpent(int amount, Player spender, PlayerChoiceContext choiceContext)
    {
        
        return Task.CompletedTask;
    }
    
    public virtual Task AfterRageGained(PlayerChoiceContext choiceContext, int amount, Player gainer)
    {
        return Task.CompletedTask;
    }
    
    public virtual Task AfterCounterActivated(PlayerChoiceContext choiceContext, CardPlay play)
    {
        return Task.CompletedTask;
    }
}