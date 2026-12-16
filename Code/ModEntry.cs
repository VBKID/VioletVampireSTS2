using System.Reflection;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Modding;
using STS2RitsuLib;
using STS2RitsuLib.Interop;

namespace VioletVampire;

[ModInitializer(nameof(Initialize))]
public static class ModEntry
{
    public const string ModId = "VioletVampire";

    public static Logger Logger { get; private set; } = null!;

    public static void Initialize()
    {
        Assembly assembly = Assembly.GetExecutingAssembly();

        Logger = RitsuLibFramework.CreateLogger(ModId);
        ModTypeDiscoveryHub.RegisterModAssembly(ModId, assembly);

        Logger.Info("Violet Vampire initialized.");
    }
}
