using BaseLib.Abstracts;
using Godot;

namespace TheSpawn.Code.Character;

public class SpawnCardPool : CustomCardPoolModel
{
    public override string Title => Spawn.CharacterId;
    
    public override Color DeckEntryCardColor => new("ff5500");
    public override Color EnergyOutlineColor => new("26140b");
    public override bool IsColorless => false;

    public override string BigEnergyIconPath => "res://images/spawn/ui/big_energy.png";
    public override string TextEnergyIconPath => "res://images/spawn/ui/text_energy.png";

    public override float H => 20/355f;
    public override float S => 1.1f;
    public override float V => 1.0f;
}