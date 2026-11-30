using EFT;
using EFT.CameraControl;
using EFT.InventoryLogic;
using HarmonyLib;
using SPT.Reflection.Patching;
using System.Collections.Generic;
using System.Reflection;

namespace TemporaryFixes.Patches;

internal class OpticRetricePatch : ModulePatch
{
    private static readonly AccessTools.FieldRef<ScopeZoomHandler, SightComponent> GetSightComponent = AccessTools.FieldRefAccess<ScopeZoomHandler, SightComponent>("_sightComponent");
    private static readonly HashSet<string> LoggedTemplates = [];

    internal static void Reset()
    {
        LoggedTemplates.Clear();
    }

    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(OpticRetrice), nameof(OpticRetrice.UpdateTransform));
    }

    [PatchPrefix]
    private static bool Prefix(OpticSight opticSight)
    {
        if (opticSight != null && opticSight.ScopeData != null && opticSight.ScopeData.Reticle != null)
        {
            return true;
        }

        if (opticSight != null)
        {
            var zoomHandler = opticSight.GetComponentInParent<ScopeZoomHandler>();
            if (zoomHandler != null)
            {
                var sightComponent = GetSightComponent(zoomHandler);
                var templateId = sightComponent?.Item?.StringTemplateId;
                if (!string.IsNullOrEmpty(templateId) && LoggedTemplates.Add(templateId))
                {
                    var scopeCache = zoomHandler.ScopeCache;
                    var scopeName = scopeCache != null ? scopeCache.name : opticSight.name;
                    var mode = scopeCache != null ? scopeCache.CurrentModeId.ToString() : "unknown";
                    Plugin.LogSource.LogWarning($"Caught a missing scope reticle and skipped its update. Template ID: {templateId}, scope: {scopeName}, mode index: {mode}.");
                }
            }
        }

        return false;
    }
}


