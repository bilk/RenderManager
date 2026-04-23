using Dalamud.Hooking;
using Dalamud.Utility.Signatures;
using FFXIVClientStructs.FFXIV.Client.Graphics.Scene;
using RenderManager.Game;
using System;

namespace RenderManager;

public class Memory : IDisposable
{
    public delegate void RenderModelsDelegate(nint thisPtr, nint a2);
    public delegate void RenderModel5Delegate(nint thisPtr, uint a2, nint a3, byte a4, nint a5, nint a6);
    public delegate void ModelRendererDelegate(nint thisPtr);
    public delegate void RenderHumanDelegate(nint thisPtr);
    public delegate void RenderCharaBaseDelegate(nint thisPtr);
    public delegate void RenderCharaBaseMatDelegate(nint thisPtr);
    public delegate void CharaUpdateAnimationsDelegate(nint thisPtr);
    public delegate void RenderTerrainDelegate(nint thisPtr);
    public delegate void RenderWaterDelegate(nint thisPtr);
    public delegate void RenderLightsDelegate(nint thisPtr, nint a2, float a3);
    public delegate void CameraSetMatricesDelegate(nint thisPtr, nint a2);
    public delegate void GeometryRendererDelegate(nint thisPtr);


    public readonly Hook<RenderModelsDelegate>? renderModelsHook;
    public readonly Hook<RenderModel5Delegate>? renderModel5Hook;
    public readonly Hook<ModelRendererDelegate>? modelRendererHook;
    public readonly Hook<RenderHumanDelegate>? renderHumanHook;
    public readonly Hook<RenderCharaBaseDelegate>? renderCharaBaseHook;
    public readonly Hook<RenderCharaBaseMatDelegate>? renderCharaBaseMatHook;
    public readonly Hook<VfxObject.Delegates.UpdateRender>? renderVfxObjectHook;
    public readonly Hook<CharaUpdateAnimationsDelegate>? charaUpdateAnimationsHook;
    public readonly Hook<RenderTerrainDelegate>? renderTerrainHook;
    public readonly Hook<RenderWaterDelegate>? renderWaterHook;
    public readonly Hook<RenderLightsDelegate>? renderLightsHook;
    public readonly Hook<CameraSetMatricesDelegate>? cameraMatricesHook;
    public readonly Hook<GeometryRendererDelegate>? geometryRendererHook;

    [Signature("83 BD ?? ?? ?? ?? ?? 0F 85 ?? ?? ?? ?? 48 89 B4 24")]
    private nint? memoryAddress;
    private MemoryReplacement? memoryPatch;

    public void ToggleHook<T>(Hook<T>? hook) where T: Delegate
    {
        if (hook == null) return;
        if (hook.IsEnabled) hook.Disable();
        else hook.Enable();
    }

    public unsafe Memory()
    {
        renderModelsHook = GameInteropProvider.HookFromSignature<RenderModelsDelegate>("E8 ?? ?? ?? ?? 48 83 7C 24 ?? ?? 48 8B 5C 24", (_, _) => { });
        renderModel5Hook = GameInteropProvider.HookFromSignature<RenderModel5Delegate>("40 53 41 56 41 57 48 81 EC ?? ?? ?? ?? 48 8B 05 ?? ?? ?? ?? 48 33 C4 48 89 44 24 ?? F6 41", (_, _, _, _, _, _) => { });
        modelRendererHook = GameInteropProvider.HookFromSignature<ModelRendererDelegate>("40 53 48 83 EC ?? 65 48 8B 04 25 ?? ?? ?? ?? 48 8B D9 8B 15 ?? ?? ?? ?? 48 89 74 24", (_) => { });
        renderHumanHook = GameInteropProvider.HookFromSignature<RenderHumanDelegate>("40 53 48 83 EC ?? 48 8B D9 E8 ?? ?? ?? ?? 48 8B CB E8 ?? ?? ?? ?? 83 BB", (_) => { });
        renderCharaBaseHook = GameInteropProvider.HookFromSignature<RenderCharaBaseDelegate>("48 89 5C 24 ?? 57 48 83 EC ?? 33 FF 48 8B D9 89 B9 ?? ?? ?? ?? 40 88 B9", (_) => { });
        renderCharaBaseMatHook = GameInteropProvider.HookFromSignature<RenderCharaBaseMatDelegate>("48 89 5C 24 ?? 48 89 6C 24 ?? 56 57 41 56 48 83 EC ?? 4C 89 7C 24", (_) => { });

        renderVfxObjectHook = GameInteropProvider.HookFromSignature<VfxObject.Delegates.UpdateRender>("48 89 7C 24 ?? 55 48 8B EC 48 83 EC ?? 48 8B 05 ?? ?? ?? ?? 48 33 C4 48 89 45 ?? 0F B6 41", (_) => { });
        charaUpdateAnimationsHook = GameInteropProvider.HookFromSignature<CharaUpdateAnimationsDelegate>("48 89 5C 24 ?? 57 48 83 EC ?? 48 8D 59 ?? BF ?? ?? ?? ?? 48 8B 0B 48 85 C9 74 ?? E8", (_) => { });
        renderTerrainHook = GameInteropProvider.HookFromSignature<RenderTerrainDelegate>("48 89 5C 24 ?? 57 48 83 EC ?? 65 48 8B 04 25 ?? ?? ?? ?? 48 8B F9 8B 15 ?? ?? ?? ?? 48 8B 1C ?? B8 ?? ?? ?? ?? 80 3C ?? ?? 75 ?? E8 ?? ?? ?? ?? B8 ?? ?? ?? ?? 48 8B 1C", (_) => { });
        renderWaterHook = GameInteropProvider.HookFromSignature<RenderWaterDelegate>("4C 8B DC 55 57 49 8D AB ?? ?? ?? ?? 48 81 EC ?? ?? ?? ?? 48 8B 05 ?? ?? ?? ?? 48 33 C4 48 89 85 ?? ?? ?? ?? 80 B9 ?? ?? ?? ?? ?? 48 8B F9 0F 84", (_) => { });
        renderLightsHook = GameInteropProvider.HookFromSignature<RenderLightsDelegate>("40 53 48 83 EC ?? 48 8B 05 ?? ?? ?? ?? 48 8B D9 F3 0F 10 05", (_,_,_) => { });
        cameraMatricesHook = GameInteropProvider.HookFromSignature<CameraSetMatricesDelegate>("E8 ?? ?? ?? ?? 0F 10 43 ?? C6 83", (_,_) => { });
        geometryRendererHook = GameInteropProvider.HookFromSignature<GeometryRendererDelegate>("48 89 5C 24 ?? 48 89 74 24 ?? 57 48 83 EC ?? 33 DB 4C 8D 99", (_) => { });

        GameInteropProvider.InitializeFromAttributes(this);
    }

    public void DisableMostRendering(bool toggle)
    {
        if (toggle)
        {
            if (memoryAddress is { } address && memoryAddress != nint.Zero)
            {
                memoryPatch = new MemoryReplacement(address + 0x6, [0x1]);
                memoryPatch.Enable();
            }
        }
        else
        {
            memoryPatch?.Disable();
        }
    }

    public void Dispose()
    {
        renderModelsHook?.Dispose();
        renderModel5Hook?.Dispose();
        modelRendererHook?.Dispose();
        renderHumanHook?.Dispose();
        renderCharaBaseHook?.Dispose();
        renderCharaBaseMatHook?.Dispose();
        renderVfxObjectHook?.Dispose();
        charaUpdateAnimationsHook?.Dispose();
        renderTerrainHook?.Dispose();
        renderWaterHook?.Dispose();
        renderLightsHook?.Dispose();
        cameraMatricesHook?.Dispose();
        geometryRendererHook?.Dispose();
        memoryPatch?.Dispose();
        memoryPatch = null;
        memoryAddress = null;
    }
}
