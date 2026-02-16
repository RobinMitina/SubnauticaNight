using UnityEngine;

namespace SubnauticaNight
{
    /// <summary>
    /// Обновляет мутность воды каждые 10 секунд и пишет каждый шаг в лог BepInEx.
    /// </summary>
    public sealed class MurkinessUpdater : MonoBehaviour
    {
        private void Update()
        {
            if (!MurkinessState.Advance(Time.deltaTime))
                return;

            float current = MurkinessState.CurrentMurkiness;
            Plugin.Logger.LogInfo($"[SubnauticaNight] Water murkiness step: {current:F0} / {MurkinessState.MaxMurkiness} (BepInEx log)");
        }
    }
}
