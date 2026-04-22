using Dalamud.Hooking;
using Dalamud.Utility.Signatures;
using FFXIVClientStructs.FFXIV.Client.Graphics.Scene;
using RenderManager.Game;
using System;

namespace RenderManager;

public class Memory : IDisposable
{
    private delegate void RenderModelsDelegate(nint thisPtr, nint a2);
    private delegate void RenderModel5Delegate(nint thisPtr, uint a2, nint a3, byte a4, nint a5, nint a6);
    private delegate void ModelRendererDelegate(nint thisPtr);
    private delegate void RenderHumanDelegate(nint thisPtr);
    private delegate void RenderCharaBaseDelegate(nint thisPtr);
    private delegate void RenderCharaBaseMatDelegate(nint thisPtr);
    private delegate void CharaUpdateAnimationsDelegate(nint thisPtr);
    private delegate void RenderTerrainDelegate(nint thisPtr);
    private delegate void RenderWaterDelegate(nint thisPtr);
    private delegate void RenderLightsDelegate(nint thisPtr, nint a2, float a3);
    private delegate void CameraSetMatricesDelegate(nint thisPtr, nint a2);
    private delegate void GeometryRendererDelegate(nint thisPtr);


    private readonly Hook<RenderModelsDelegate>? renderModelsHook;
    private readonly Hook<RenderModel5Delegate>? renderModel5Hook;
    private readonly Hook<ModelRendererDelegate>? modelRendererHook;
    private readonly Hook<RenderHumanDelegate>? renderHumanHook;
    private readonly Hook<RenderCharaBaseDelegate>? renderCharaBaseHook;
    private readonly Hook<RenderCharaBaseMatDelegate>? renderCharaBaseMatHook;
    private readonly Hook<VfxObject.Delegates.UpdateRender>? renderVfxObjectHook;
    private readonly Hook<CharaUpdateAnimationsDelegate>? charaUpdateAnimationsHook;
    private readonly Hook<RenderTerrainDelegate>? renderTerrainHook;
    private readonly Hook<RenderWaterDelegate>? renderWaterHook;
    private readonly Hook<RenderLightsDelegate>? renderLightsHook;
    private readonly Hook<CameraSetMatricesDelegate>? cameraMatricesHook;
    private readonly Hook<GeometryRendererDelegate>? geometryRendererHook;

    [Signature("83 BD ?? ?? ?? ?? ?? 0F 85 ?? ?? ?? ?? 48 89 B4 24")]
    private nint? memoryAddress;
    private MemoryReplacement? memoryPatch;

    public unsafe Memory()
    {
        renderModelsHook = GameInteropProvider.HookFromSignature<RenderModelsDelegate>("E8 ?? ?? ?? ?? 48 83 7C 24 ?? ?? 48 8B 5C 24", RenderModelsDetour);
        renderModelsHook.Enable();
        renderModel5Hook = GameInteropProvider.HookFromSignature<RenderModel5Delegate>("40 53 41 56 41 57 48 81 EC ?? ?? ?? ?? 48 8B 05 ?? ?? ?? ?? 48 33 C4 48 89 44 24 ?? F6 41", RenderModel5Detour);
        renderModel5Hook.Enable();
        modelRendererHook = GameInteropProvider.HookFromSignature<ModelRendererDelegate>("40 53 48 83 EC ?? 65 48 8B 04 25 ?? ?? ?? ?? 48 8B D9 8B 15 ?? ?? ?? ?? 48 89 74 24", ModelRendererDetour);
        modelRendererHook.Enable();
        renderHumanHook = GameInteropProvider.HookFromSignature<RenderHumanDelegate>("40 53 48 83 EC ?? 48 8B D9 E8 ?? ?? ?? ?? 48 8B CB E8 ?? ?? ?? ?? 83 BB", RenderHumanDetour);
        renderHumanHook.Enable();
        renderCharaBaseHook = GameInteropProvider.HookFromSignature<RenderCharaBaseDelegate>("48 89 5C 24 ?? 57 48 83 EC ?? 33 FF 48 8B D9 89 B9 ?? ?? ?? ?? 40 88 B9", RenderCharaBaseDetour);
        renderCharaBaseHook.Enable();
        renderCharaBaseMatHook = GameInteropProvider.HookFromSignature<RenderCharaBaseMatDelegate>("48 89 5C 24 ?? 48 89 6C 24 ?? 56 57 41 56 48 83 EC ?? 4C 89 7C 24", RenderCharaBaseMatDetour);
        renderCharaBaseMatHook.Enable();
        renderVfxObjectHook = GameInteropProvider.HookFromSignature<VfxObject.Delegates.UpdateRender>("48 89 7C 24 ?? 55 48 8B EC 48 83 EC ?? 48 8B 05 ?? ?? ?? ?? 48 33 C4 48 89 45 ?? 0F B6 41", RenderVfxObjectDetour);
        renderVfxObjectHook.Enable();
        charaUpdateAnimationsHook = GameInteropProvider.HookFromSignature<CharaUpdateAnimationsDelegate>("48 89 5C 24 ?? 57 48 83 EC ?? 48 8D 59 ?? BF ?? ?? ?? ?? 48 8B 0B 48 85 C9 74 ?? E8", CharaUpdateAnimationsDetour);
        charaUpdateAnimationsHook.Enable();
        renderTerrainHook = GameInteropProvider.HookFromSignature<RenderTerrainDelegate>("48 89 5C 24 ?? 57 48 83 EC ?? 65 48 8B 04 25 ?? ?? ?? ?? 48 8B F9 8B 15 ?? ?? ?? ?? 48 8B 1C ?? B8 ?? ?? ?? ?? 80 3C ?? ?? 75 ?? E8 ?? ?? ?? ?? B8 ?? ?? ?? ?? 48 8B 1C", RenderTerrainDetour);
        renderTerrainHook.Enable();
        renderWaterHook = GameInteropProvider.HookFromSignature<RenderWaterDelegate>("4C 8B DC 55 57 49 8D AB ?? ?? ?? ?? 48 81 EC ?? ?? ?? ?? 48 8B 05 ?? ?? ?? ?? 48 33 C4 48 89 85 ?? ?? ?? ?? 80 B9 ?? ?? ?? ?? ?? 48 8B F9 0F 84", RenderWaterDetour);
        renderWaterHook.Enable();
        renderLightsHook = GameInteropProvider.HookFromSignature<RenderLightsDelegate>("40 53 48 83 EC ?? 48 8B 05 ?? ?? ?? ?? 48 8B D9 F3 0F 10 05", RenderLightsDetour);
        renderLightsHook.Enable();
        cameraMatricesHook = GameInteropProvider.HookFromSignature<CameraSetMatricesDelegate>("E8 ?? ?? ?? ?? 0F 10 43 ?? C6 83", CameraMatricesDetour);
        cameraMatricesHook.Enable();
        geometryRendererHook = GameInteropProvider.HookFromSignature<GeometryRendererDelegate>("48 89 5C 24 ?? 48 89 74 24 ?? 57 48 83 EC ?? 33 DB 4C 8D 99", GeometryRendererDetour);
        geometryRendererHook.Enable();

        GameInteropProvider.InitializeFromAttributes(this);
    }

    private void RenderModelsDetour(nint thisPtr, nint a2)
    {
        if (!C.DisableModels) renderModelsHook!.Original(thisPtr, a2);
    }

    private void RenderModel5Detour(nint thisPtr, uint a2, nint a3, byte a4, nint a5, nint a6)
    {
        if (!C.DisableModels) renderModel5Hook!.Original(thisPtr, a2, a3, a4, a5, a6);
    }

    private void ModelRendererDetour(nint thisPtr)
    {
        if (!C.DisableModels) modelRendererHook!.Original(thisPtr);
    }

    private void RenderHumanDetour(nint thisPtr)
    {
        if (!C.DisableModels) renderHumanHook!.Original(thisPtr);
    }

    private void RenderCharaBaseDetour(nint thisPtr)
    {
        if (!C.DisableModels) renderCharaBaseHook!.Original(thisPtr);
    }

    private void RenderCharaBaseMatDetour(nint thisPtr)
    {
        if (!C.DisableModels) renderCharaBaseMatHook!.Original(thisPtr);
    }

    private unsafe void RenderVfxObjectDetour(VfxObject* thisPtr)
    {
        if (!C.DisableVfxObject) renderVfxObjectHook!.Original(thisPtr);
    }

    private void CharaUpdateAnimationsDetour(nint thisPtr)
    {
        if (!C.DisableCharaAnimations) charaUpdateAnimationsHook!.Original(thisPtr);
    }

    private void RenderTerrainDetour(nint thisPtr)
    {
        if (!C.DisableTerrain) renderTerrainHook!.Original(thisPtr);
    }

    private void RenderWaterDetour(nint thisPtr)
    {
        if (!C.DisableWater) renderWaterHook!.Original(thisPtr);
    }

    private void RenderLightsDetour(nint thisPtr, nint a2, float a3)
    {
        if (!C.DisableLights) renderLightsHook!.Original(thisPtr, a2, a3);
    }

    private void CameraMatricesDetour(nint thisPtr, nint a2)
    {
        if (!C.DisableCameraMatrices) cameraMatricesHook!.Original(thisPtr, a2);
    }

    private void GeometryRendererDetour(nint thisPtr)
    {
        if (!C.DisableGeometryRenderer) geometryRendererHook!.Original(thisPtr);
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
