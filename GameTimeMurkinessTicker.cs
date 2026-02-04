using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace SubnauticaNight
{
    /// <summary>
    /// Патчит DayNightCycle и каждый кадр вызывает таймер мутности (реальное время).
    /// </summary>
    [HarmonyPatch]
    internal static class GameTimeMurkinessTicker
    {
        [HarmonyTargetMethod]
        private static MethodBase? TargetMethod()
        {
            var dayNightType = AccessTools.TypeByName("DayNightCycle");
            if (dayNightType == null)
            {
                Plugin.Logger.LogWarning("[SubnauticaNight] DayNightCycle not found; murkiness timer will not tick.");
                return null!;
            }

            var update = AccessTools.Method(dayNightType, "Update", Type.EmptyTypes);
            if (update == null)
            {
                update = AccessTools.Method(dayNightType, "CycleUpdate", Type.EmptyTypes);
            }

            if (update == null)
            {
                Plugin.Logger.LogWarning("[SubnauticaNight] DayNightCycle.Update/CycleUpdate not found; murkiness timer will not tick.");
                return null!;
            }

            Plugin.Logger.LogInfo("[SubnauticaNight] Murkiness timer bound to DayNightCycle (real time).");
            return update;
        }

        [HarmonyPostfix]
        private static void DayNightCycle_Update_Postfix()
        {
            WaterscapeMurkinessPatch.TickMurkinessTimer();
        }
    }
}
