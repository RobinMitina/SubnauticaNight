using System;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;
using UnityEngine.SceneManagement;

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

        var harmony = new Harmony(PluginInfo.PLUGIN_GUID);
        harmony.PatchAll(typeof(Plugin).Assembly);

        SceneManager.sceneLoaded += OnSceneLoaded;

        Logger.LogInfo($"{PluginInfo.PLUGIN_NAME} loaded. Log file: {Paths.BepInExRootPath}/LogOutput.log");
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != "Main") return;

        Logger.LogInfo("Game world loaded! Applying max water murkiness to all biomes...");
        ApplyMaxMurkinessToAllBiomes();
    }

    /// <summary>
    /// Sets murkiness to max (1.0) on all biomes via WaterBiomeManager, then Rebuild.
    /// Matches the approach used by the Murky Waters / RisingWatersBiomeFog reference plugin.
    /// </summary>
    private void ApplyMaxMurkinessToAllBiomes()
    {
        try
        {
            var managerType = AccessTools.TypeByName("WaterBiomeManager");
            if (managerType == null)
            {
                Logger.LogWarning("[SubnauticaNight] WaterBiomeManager type not found.");
                return;
            }

            var mainProp = AccessTools.Property(managerType, "main");
            if (mainProp == null)
            {
                Logger.LogWarning("[SubnauticaNight] WaterBiomeManager.main not found.");
                return;
            }

            var manager = mainProp.GetValue(null);
            if (manager == null)
            {
                Logger.LogWarning("[SubnauticaNight] WaterBiomeManager.main is null (game not ready?).");
                return;
            }

            var biomeSettingsProp = AccessTools.Property(managerType, "biomeSettings");
            var biomeSettingsField = AccessTools.Field(managerType, "biomeSettings");
            var biomeSettings = biomeSettingsProp?.GetValue(manager) ?? biomeSettingsField?.GetValue(manager);
            if (biomeSettings == null)
            {
                Logger.LogWarning("[SubnauticaNight] biomeSettings not found.");
                return;
            }

            var enumerable = biomeSettings as System.Collections.IEnumerable;
            if (enumerable == null)
            {
                Logger.LogWarning("[SubnauticaNight] biomeSettings is not enumerable.");
                return;
            }

            const float maxMurkiness = 1f;
            int count = 0;

            foreach (var entry in enumerable)
            {
                if (entry == null) continue;
                var settings = Traverse.Create(entry).Property("settings").GetValue();
                if (settings == null) settings = Traverse.Create(entry).Field("settings").GetValue();
                if (settings == null) continue;

                Traverse.Create(settings).Field("murkiness").SetValue(maxMurkiness);
                count++;
            }

            var rebuildMethod = AccessTools.Method(managerType, "Rebuild");
            rebuildMethod?.Invoke(manager, null);

            Logger.LogInfo($"[SubnauticaNight] Set max murkiness ({maxMurkiness}) on {count} biomes and called Rebuild.");
        }
        catch (Exception ex)
        {
            Logger.LogError($"[SubnauticaNight] ApplyMaxMurkinessToAllBiomes failed: {ex}");
        }
    }
}
