using BaseLib.Extensions;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace TheSpawn.Code.Character;

public class EmbersVar : DynamicVar
{
    private static  string name = "EmbersPower";
    
    public EmbersVar(decimal baseValue) : base(name, baseValue)
    {
        this.WithTooltip("EMBERS");
    }
}