using BepInEx.Configuration;
using Nautilus.Handlers;
using Nautilus.Options;

namespace SubnauticaNight;

/// <summary>
/// Опции мода в меню настроек игры: Options → Mods → SubnauticaNight.
/// Ползунок показывает и позволяет менять текущую мутность воды.
/// </summary>
internal sealed class SubnauticaNightModOptions : ModOptions
{
    public SubnauticaNightModOptions(ConfigEntry<float> murkinessDisplay) : base(PluginInfo.PLUGIN_NAME)
    {
        var slider = murkinessDisplay.ToModSliderOption(
            MurkinessState.MinMurkiness,
            MurkinessState.MaxMurkiness,
            step: 1f,
            floatFormat: "{0:F0}");
        slider.OnChanged += (_, e) => MurkinessState.SetCurrentMurkiness(e.Value);
        AddItem(slider);
    }
}
