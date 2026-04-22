using Dalamud.Configuration;
using FFXIVClientStructs.FFXIV.Client.Game.UI;
using System;

namespace RenderManager;

[Serializable]
public class Configuration : IPluginConfiguration
{
    public int Version { get; set; } = 0;

    public bool DisableModels { get; set; } = false;
    public bool DisableVfxObject { get; set; } = false;
    public bool DisableCharaAnimations { get; set; } = false;
    public bool DisableTerrain { get; set; } = false;
    public bool DisableWater { get; set; } = false;
    public bool DisableLights { get; set; } = false;
    public bool DisableCameraMatrices { get; set; } = false;
    public bool DisableGeometryRenderer { get; set; } = false;
    public bool DisableMostRendering { get; set; } = false;

    public void Save()
    {
        PluginInterface.SavePluginConfig(this);
    }
}
