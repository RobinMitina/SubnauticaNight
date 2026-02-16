using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace SubnauticaNight
{
    /// <summary>
    /// Makes water globally murkier by patching WaterscapeVolume.Settings.GetExtinctionAndScatteringCoefficients.
    /// Murkiness increases gradually from min to max (step every 10s) via MurkinessState.
    /// </summary>
    [HarmonyPatch]
    internal static class WaterscapeMurkinessPatch
    {

        [HarmonyTargetMethod]
        private static MethodBase? TargetMethod()
        {
            Plugin.Logger.LogInfo("[SubnauticaNight] Water murkiness: resolving target type...");

            // Вложенный тип в C# в отражении: "Outer+Inner". Пробуем варианты.
            var typeNames = new[] { "WaterscapeVolume+Settings", "WaterscapeVolume.Settings" };
            Type? settingsType = null;
            foreach (var name in typeNames)
            {
                settingsType = AccessTools.TypeByName(name);
                if (settingsType != null)
                {
                    Plugin.Logger.LogInfo($"[SubnauticaNight] Water murkiness: type found: {settingsType.FullName}");
                    break;
                }
            }

            if (settingsType == null)
            {
                Plugin.Logger.LogError("[SubnauticaNight] Water murkiness: WaterscapeVolume.Settings type not found (tried: " + string.Join(", ", typeNames) + "). Patch disabled. Check that you are in Subnautica (not Below Zero) and game assembly is loaded.");
                return null!;
            }

            var method = AccessTools.Method(settingsType, "GetExtinctionAndScatteringCoefficients", Type.EmptyTypes);
            if (method == null)
            {
                Plugin.Logger.LogError("[SubnauticaNight] Water murkiness: GetExtinctionAndScatteringCoefficients() not found. Patch disabled.");
                return null!;
            }

            Plugin.Logger.LogInfo("[SubnauticaNight] Water murkiness: target method found and patched successfully.");
            return method;
        }

        /// <summary>
        /// Prefix полностью заменяет оригинальный расчёт коэффициентов, делая воду мутнее.
        /// Формула основана на реализации параметра Murkiness из мода ExtraOptions.
        /// </summary>
        /// <param name="__instance">Экземпляр настроек воды.</param>
        /// <param name="__result">Результат, который увидит игра.</param>
        /// <returns>false, чтобы пропустить оригинальный метод.</returns>
        private static bool _loggedFirstSuccess;

        [HarmonyPrefix]
        private static bool GetExtinctionAndScatteringCoefficients_Prefix(object __instance, ref Vector4 __result)
        {
            try
            {
                // Через Traverse получаем приватные поля без прямой ссылки на игровые типы.
                var t = Traverse.Create(__instance);

                float murkiness = t.Field("murkiness").GetValue<float>();
                Vector3 absorption = t.Field("absorption").GetValue<Vector3>();
                float scattering = t.Field("scattering").GetValue<float>();

                // Формула из ExtraOptions:
                // m = 1 - clamp(M / 200, 0, 1)
                // mv = m * 180 + 10
                // d = murkiness / mv
                // result = (absorption + scattering * 1) * d  (в Vector4, w = scattering * d)
                float currentMurkiness = MurkinessState.CurrentMurkiness;
                var slider01 = Mathf.Clamp(currentMurkiness / 200.0f, 0.0f, 1.0f);
                var m = 1.0f - slider01;
                var mv = m * 180.0f + 10.0f;
                float d = murkiness / mv;

                Vector3 vector = absorption + scattering * Vector3.one;
                __result = new Vector4(vector.x, vector.y, vector.z, scattering) * d;

                if (!_loggedFirstSuccess)
                {
                    _loggedFirstSuccess = true;
                    Plugin.Logger.LogInfo($"[SubnauticaNight] Water murkiness applied (current: {currentMurkiness:F0}).");
                }

                return false; // пропускаем оригинальный метод
            }
            catch (Exception e)
            {
                Plugin.Logger.LogError($"Failed to apply water murkiness patch: {e}");
                // Если что-то сломалось — не блокируем оригинальную логику.
                return true;
            }
        }
    }
}

