using BaseLib.Abstracts;
using Godot;

namespace TheSpawn.Code.Character;

public class SpawnRelicPool : CustomRelicPoolModel
{
    public override string EnergyColorName => Spawn.CharacterId;
    public override Color LabOutlineColor => Spawn.Color;
}