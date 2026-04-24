using Dalamud.Game.Command;
using Dalamud.IoC;
using Dalamud.Plugin;
using Dalamud.Interface.Windowing;
using Dalamud.Plugin.Services;
using RenderManager.UI;

namespace RenderManager;

public sealed class Plugin : IDalamudPlugin
{
    [PluginService] internal static IDalamudPluginInterface PluginInterface { get; private set; } = null!;
    [PluginService] internal static ICommandManager CommandManager { get; private set; } = null!;
    [PluginService] internal static IGameInteropProvider GameInteropProvider { get; private set; } = null!;
    [PluginService] internal static IPluginLog PLog { get; private set; } = null!;
    

    public readonly WindowSystem WindowSystem = new("RenderManager");
    private MainWindow mainWindow;
    public static Plugin P = null!;
    public static Configuration C = null!;
    public Memory memory = null!;

    public Plugin()
    {
        P = this;
        C = PluginInterface.GetPluginConfig() as Configuration ?? new Configuration();

        mainWindow = new MainWindow(this);
        memory = new Memory();
        WindowSystem.AddWindow(mainWindow);

        CommandManager.AddHandler("/renderm", new CommandInfo(OnCommand)
        {
            HelpMessage = "Opens UI"
        });

        PluginInterface.UiBuilder.Draw += WindowSystem.Draw;

        PluginInterface.UiBuilder.OpenMainUi += ToggleMainUi;
    }

    public void Dispose()
    {
        PluginInterface.UiBuilder.Draw -= WindowSystem.Draw;
        PluginInterface.UiBuilder.OpenMainUi -= ToggleMainUi;
        
        WindowSystem.RemoveAllWindows();

        mainWindow.Dispose();
        memory.Dispose();

        CommandManager.RemoveHandler("/renderm");
    }

    private void OnCommand(string command, string args)
    {
        mainWindow.Toggle();
    }
    
    public void ToggleMainUi() => mainWindow.Toggle();
}
