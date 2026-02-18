using System;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using Nautilus.Handlers;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SubnauticaNight;

[BepInPlugin(PluginInfo.PLUGIN_GUID, PluginInfo.PLUGIN_NAME, PluginInfo.PLUGIN_VERSION)]
[BepInDependency("com.snmodding.nautilus", BepInDependency.DependencyFlags.SoftDependency)]
public sealed class Plugin : BaseUnityPlugin
{
    internal static new ManualLogSource Logger { get; private set; } = null!;

    private ConfigEntry<float>? _murkinessDisplay;

    private void Awake()
    {
        Logger = base.Logger;
        Logger.LogInfo($"Loading {PluginInfo.PLUGIN_NAME} v{PluginInfo.PLUGIN_VERSION}");

        _murkinessDisplay = Config.Bind(
            "Display",
            "CurrentMurkiness",
            0f,
            new ConfigDescription(
                "Текущая мутность воды (0–200). Обновляется автоматически. Ползунок в настройках игры: Options → Mods → SubnauticaNight.",
                new AcceptableValueRange<float>(MurkinessState.MinMurkiness, MurkinessState.MaxMurkiness)));

        try
        {
            OptionsPanelHandler.RegisterModOptions(new SubnauticaNightModOptions(_murkinessDisplay));
            Logger.LogInfo("[SubnauticaNight] Registered options in game Settings (Options → Mods).");
        }
        catch (Exception ex)
        {
            Logger.LogWarning($"[SubnauticaNight] Could not add slider to game Settings (Nautilus may be missing): {ex.Message}");
        }

        var harmony = new Harmony(PluginInfo.PLUGIN_GUID);
        harmony.PatchAll(typeof(Plugin).Assembly);

        SceneManager.sceneLoaded += OnSceneLoaded;

        Logger.LogInfo($"{PluginInfo.PLUGIN_NAME} loaded. Log file: {Paths.BepInExRootPath}/LogOutput.log");
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != "Main") return;

        MurkinessState.Reset();
        if (_murkinessDisplay != null)
            MurkinessState.SetDisplayConfig(_murkinessDisplay);

        var go = new GameObject("SubnauticaNight_MurkinessUpdater");
        go.AddComponent<MurkinessUpdater>();
        DontDestroyOnLoad(go);
        Logger.LogInfo("Game world loaded! Applying water murkiness (gradual 0→200, step 10s)...");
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

            object? manager = null;
            foreach (var name in new[] { "main", "Main", "instance", "Instance" })
            {
                var field = AccessTools.Field(managerType, name);
                if (field != null)
                {
                    manager = field.GetValue(null);
                    if (manager != null) break;
                }
                var prop = AccessTools.Property(managerType, name);
                if (prop != null)
                {
                    manager = prop.GetValue(null);
                    if (manager != null) break;
                }
            }
            if (manager == null)
            {
                Logger.LogWarning("[SubnauticaNight] WaterBiomeManager singleton (main/Main/instance/Instance) not found or null.");
                return;
            }

            object? biomeSettings = null;
            var biomeSettingsField = AccessTools.Field(managerType, "biomeSettings");
            if (biomeSettingsField != null)
                biomeSettings = biomeSettingsField.GetValue(manager);
            if (biomeSettings == null)
            {
                var biomeSettingsProp = AccessTools.Property(managerType, "biomeSettings");
                biomeSettings = biomeSettingsProp?.GetValue(manager);
            }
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
