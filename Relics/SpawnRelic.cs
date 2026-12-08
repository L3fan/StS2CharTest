using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Relics;
using TheSpawn.Cards;

namespace TheSpawn.Code.Relics;

public abstract class SpawnRelic : CustomRelicModel, SpawnModel
{
    public virtual Task OnBlaze(bool triggerEffects = true)
    {
        return Task.CompletedTask;
    }
}