using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Windowing;

namespace RenderManager.Windows;

public class MainWindow : Window, IDisposable
{
    public MainWindow(Plugin plugin) : base("Main Page", ImGuiWindowFlags.NoScrollbar | ImGuiWindowFlags.NoScrollWithMouse)
    {
        Size = new Vector2(400, 400);
    }

    public void Dispose() { }

    public override void Draw()
    {
        
    }
}
