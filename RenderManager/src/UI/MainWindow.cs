using Dalamud.Bindings.ImGui;
using Dalamud.Hooking;
using Dalamud.Interface.Windowing;
using System;

namespace RenderManager.UI;

public class MainWindow : Window, IDisposable
{
    public MainWindow(Plugin plugin) : base($"Main Page {P.GetType().Assembly.GetName().Version}", ImGuiWindowFlags.NoScrollbar | ImGuiWindowFlags.NoResize)
    {
        Size = new(400, 400);
    }

    public void Dispose() { }

    public override void Draw()
    {
        ImGui.Text("[!] indicates that the option has a high chance of crashing.");

        var disableModels = C.DisableModels;
        if (ImGui.Checkbox("Disable Models", ref disableModels))
        {
            C.DisableModels = disableModels;
            P.memory.ToggleHook(P.memory.renderModelsHook);
            P.memory.ToggleHook(P.memory.renderModel5Hook);
            P.memory.ToggleHook(P.memory.modelRendererHook);
            P.memory.ToggleHook(P.memory.renderHumanHook);
            P.memory.ToggleHook(P.memory.renderCharaBaseHook);
            P.memory.ToggleHook(P.memory.renderCharaBaseMatHook);
        }

        Checkbox("Disable VFX", () => C.DisableVfxObject, v => C.DisableVfxObject = v, P.memory.renderVfxObjectHook);
        Checkbox("Disable Character Animations", () => C.DisableCharaAnimations, v => C.DisableCharaAnimations = v, P.memory.charaUpdateAnimationsHook);
        Checkbox("Disable Terrain", () => C.DisableTerrain, v => C.DisableTerrain = v, P.memory.renderVfxObjectHook);
        Checkbox("Disable Water", () => C.DisableWater, v => C.DisableWater = v, P.memory.renderWaterHook);
        Checkbox("Disable Lights", () => C.DisableLights, v => C.DisableLights = v, P.memory.renderLightsHook);
        Checkbox("Disable Camera Matrices", () => C.DisableCameraMatrices, v => C.DisableCameraMatrices = v, P.memory.cameraMatricesHook);
        Checkbox("[!] Disable Geometry Renderer", () => C.DisableGeometryRenderer, v => C.DisableGeometryRenderer = v, P.memory.geometryRendererHook);

        var disableMostRendering = C.DisableMostRendering;
        if (ImGui.Checkbox("Disable Most Rendering", ref disableMostRendering))
        {
            C.DisableMostRendering = disableMostRendering;
            P.memory.DisableMostRendering(disableMostRendering);
        }
    }

    private void Checkbox<T>(string label, Func<bool> get, Action<bool> set, Hook<T>? hook = null) where T : Delegate
    {
        var value = get();

        if (ImGui.Checkbox(label, ref value))
        {
            set(value);
            P.memory.ToggleHook(hook);
            C.Save();
        }
    }
}
