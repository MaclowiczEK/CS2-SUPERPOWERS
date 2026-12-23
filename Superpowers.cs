
using CounterStrikeSharp.API.Core;

namespace SUPERPOWERS;

public class Superpowers : BasePlugin
{
    public override string ModuleName => "CS2 SUPERPOWERS";

    public override string ModuleVersion => "0.1.0";

    public override void Load(bool hotReload)
    {
        Console.WriteLine("[SUPERPOWERS] Plugin loaded successfully!");
        Console.WriteLine("[SUPERPOWERS] Welcome to the battlefield!");
    }
}
