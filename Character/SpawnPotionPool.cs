using BaseLib.Abstracts;
using Godot;

namespace TheSpawn.Code.Character;

public class SpawnPotionPool : CustomPotionPoolModel
{
    public override string EnergyColorName => Spawn.CharacterId;
    public override Color LabOutlineColor => Spawn.Color;
}