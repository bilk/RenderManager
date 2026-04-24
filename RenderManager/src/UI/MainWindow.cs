using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Windowing;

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

        Checkbox("Disable Models", () => C.DisableModels, v => C.DisableModels = v);
        Checkbox("Disable VFX", () => C.DisableVfxObject, v => C.DisableVfxObject = v);
        Checkbox("Disable Character Animations", () => C.DisableCharaAnimations, v => C.DisableCharaAnimations = v);
        Checkbox("Disable Terrain", () => C.DisableTerrain, v => C.DisableTerrain = v);
        Checkbox("Disable Water", () => C.DisableWater, v => C.DisableWater = v);
        Checkbox("Disable Lights", () => C.DisableLights, v => C.DisableLights = v);
        Checkbox("Disable Camera Matrices", () => C.DisableCameraMatrices, v => C.DisableCameraMatrices = v);
        Checkbox("[!] Disable Geometry Renderer", () => C.DisableGeometryRenderer, v => C.DisableGeometryRenderer = v);

        var disableMostRendering = C.DisableMostRendering;
        if (ImGui.Checkbox("Disable Most Rendering", ref disableMostRendering))
        {
            C.DisableMostRendering = disableMostRendering;
            P.memory.DisableMostRendering(disableMostRendering);
            C.Save();
        }
    }

    private void Checkbox(string label, Func<bool> get, Action<bool> set)
    {
        var value = get();

        if (ImGui.Checkbox(label, ref value))
        {
            set(value);
            C.Save();
        }
    }
}
