using EFT;
using HarmonyLib;
using SPT.Reflection.Patching;
using System.Reflection;

namespace TemporaryFixes.Patches;

internal class OnGameStartedPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(GameWorld), nameof(GameWorld.OnGameStarted));
    }

    [PatchPrefix]
    private static void Prefix()
    {
        OpticRetricePatch.Reset();
    }
}
