using AnthonyFunnyMod.Scripts.NetWork;
using HarmonyLib;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Modding;
using STS2RitsuLib;
using STS2RitsuLib.Interop;
using System.Reflection;

namespace AnthonyFunnyMod.Scripts;

[ModInitializer(nameof(Initlaize))]
public class ModMain
{

    public const string ModId = "AnthonyFunnyMod";
    public static readonly Logger Logger = RitsuLibFramework.CreateLogger(ModId);
    public static void Initlaize()
    {
        Harmony harmony = new("cn.thecoldworld.AnthonyFunnyMod");
        harmony.PatchAll();
        Assembly assembly = Assembly.GetExecutingAssembly();
        RitsuLibFramework.EnsureGodotScriptsRegistered(assembly, Logger);
        ModTypeDiscoveryHub.RegisterModAssembly(ModId, assembly);
        DeathSync.Register();
    }
}
