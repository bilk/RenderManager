using Dalamud.Hooking;
using Dalamud.Utility.Signatures;
using RenderManager.Attributes;
using RenderManager.Game;

namespace RenderManager;

public partial class Memory : IDisposable
{
    [Signature("83 BD ?? ?? ?? ?? ?? 0F 85 ?? ?? ?? ?? 48 89 B4 24")]
    private nint? memoryAddress;
    private MemoryReplacement? memoryPatch;

    public void ToggleHook<T>(Hook<T>? hook) where T: Delegate
    {
        if (hook == null) return;
        if (hook.IsEnabled) hook.Disable();
        else hook.Enable();
    }

    [SigConditionHook("E8 ?? ?? ?? ?? 48 83 7C 24 ?? ?? 48 8B 5C 24", nameof(C.DisableModels))]
    private partial void RenderModels(nint thisPtr, nint a2);

    [SigConditionHook("40 53 41 56 41 57 48 81 EC ?? ?? ?? ?? 48 8B 05 ?? ?? ?? ?? 48 33 C4 48 89 44 24 ?? F6 41", nameof(C.DisableModels))]
    private partial void RenderModel5(nint thisPtr, uint a2, nint a3, byte a4, nint a5, nint a6);

    [SigConditionHook("40 53 48 83 EC ?? 65 48 8B 04 25 ?? ?? ?? ?? 48 8B D9 8B 15 ?? ?? ?? ?? 48 89 74 24", nameof(C.DisableModels))]
    private partial void ModelRenderer(nint thisPtr);

    [SigConditionHook("40 53 48 83 EC ?? 48 8B D9 E8 ?? ?? ?? ?? 48 8B CB E8 ?? ?? ?? ?? 83 BB", nameof(C.DisableModels))]
    private partial void RenderHuman(nint thisPtr);

    [SigConditionHook("48 89 5C 24 ?? 57 48 83 EC ?? 33 FF 48 8B D9 89 B9 ?? ?? ?? ?? 40 88 B9", nameof(C.DisableModels))]
    private partial void RenderCharaBase(nint thisPtr);

    [SigConditionHook("48 89 5C 24 ?? 48 89 6C 24 ?? 56 57 41 56 48 83 EC ?? 4C 89 7C 24", nameof(C.DisableModels))]
    private partial void RenderCharaBaseMat(nint thisPtr);

    [SigConditionHook("48 89 7C 24 ?? 55 48 8B EC 48 83 EC ?? 48 8B 05 ?? ?? ?? ?? 48 33 C4 48 89 45 ?? 0F B6 41", nameof(C.DisableVfxObject))]
    private partial void RenderVfx(nint thisPtr);

    [SigConditionHook("48 89 5C 24 ?? 57 48 83 EC ?? 48 8D 59 ?? BF ?? ?? ?? ?? 48 8B 0B 48 85 C9 74 ?? E8", nameof(C.DisableCharaAnimations))]
    private partial void UpdateCharaAnimations(nint thisPtr);

    [SigConditionHook("48 89 5C 24 ?? 57 48 83 EC ?? 65 48 8B 04 25 ?? ?? ?? ?? 48 8B F9 8B 15 ?? ?? ?? ?? 48 8B 1C ?? B8 ?? ?? ?? ?? 80 3C ?? ?? 75 ?? E8 ?? ?? ?? ?? B8 ?? ?? ?? ?? 48 8B 1C", nameof(C.DisableTerrain))]
    private partial void RenderTerrain(nint thisPtr);

    [SigConditionHook("4C 8B DC 55 57 49 8D AB ?? ?? ?? ?? 48 81 EC ?? ?? ?? ?? 48 8B 05 ?? ?? ?? ?? 48 33 C4 48 89 85 ?? ?? ?? ?? 80 B9 ?? ?? ?? ?? ?? 48 8B F9 0F 84", nameof(C.DisableWater))]
    private partial void RenderWater(nint thisPtr);

    [SigConditionHook("40 53 48 83 EC ?? 48 8B 05 ?? ?? ?? ?? 48 8B D9 F3 0F 10 05", nameof(C.DisableLights))]
    private partial void RenderLights(nint thisPtr, nint a2, float a3);

    [SigConditionHook("E8 ?? ?? ?? ?? 0F 10 43 ?? C6 83", nameof(C.DisableCameraMatrices))]
    private partial void SetCameraMatrices(nint thisPtr, nint a2);

    [SigConditionHook("48 89 5C 24 ?? 48 89 74 24 ?? 57 48 83 EC ?? 33 DB 4C 8D 99", nameof(C.DisableGeometryRenderer))]
    private partial void GeometryRenderer(nint thisPtr);


    public Memory()
    {
        SetupHooks();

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
        DisposeHooks();
        memoryPatch?.Dispose();
        memoryPatch = null;
        memoryAddress = null;
    }
}
