using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

namespace SubnauticaNight;

[BepInPlugin(PluginInfo.PLUGIN_GUID, PluginInfo.PLUGIN_NAME, PluginInfo.PLUGIN_VERSION)]
[BepInDependency("com.snmodding.nautilus", BepInDependency.DependencyFlags.SoftDependency)]
public sealed class Plugin : BaseUnityPlugin
{
    internal static new ManualLogSource Logger { get; private set; } = null!;

    private void Awake()
    {
        Logger = base.Logger;
        Logger.LogInfo($"Loading {PluginInfo.PLUGIN_NAME} v{PluginInfo.PLUGIN_VERSION}");

        // Harmony 2.x API: создаём экземпляр и патчим все типы в сборке
        var harmony = new Harmony(PluginInfo.PLUGIN_GUID);
        harmony.PatchAll(typeof(Plugin).Assembly);

        Logger.LogInfo($"{PluginInfo.PLUGIN_NAME} loaded. Log file: {Paths.BepInExRootPath}/LogOutput.log");
    }
}
