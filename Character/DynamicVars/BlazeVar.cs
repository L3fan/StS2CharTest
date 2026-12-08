using BaseLib.Extensions;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace TheSpawn.Code.Character;

public class BlazeVar : DynamicVar
{
    private static  string name = "Blaze";
    
    public BlazeVar(decimal baseValue) : base(name, baseValue)
    {
        this.WithTooltip("BLAZE");
    }
}