// SPDX-FileCopyrightText: 2026 baobaolaodie
// SPDX-License-Identifier: GPL-3.0-only

#nullable enable
using HarmonyLib;
using Verse;

namespace SylvieMod;

/// <summary>
/// Harmony initialization for SylvieMod.
/// </summary>
[StaticConstructorOnStartup]
public static class HarmonyInit
{
    private const string HarmonyId = "com.sylvie.specialtrader";

    static HarmonyInit()
    {
        SylvieDebug.Message("[SylvieMod] HarmonyInit: Starting patch process...");
        
        Harmony harmony = new Harmony(HarmonyId);
        harmony.PatchAll(typeof(HarmonyInit).Assembly);
        
        bool ceActive = ModsConfig.IsActive(SylvieCeCompat.CePackageId);
        var asmVersion = typeof(HarmonyInit).Assembly.GetName().Version;
        SylvieLog.Info($"[SylvieMod] Harmony initialization completed; assembly={asmVersion}; Combat Extended={(ceActive ? "active" : "inactive")}");
        LogPatchedMethods(harmony);
    }

    private static void LogPatchedMethods(Harmony harmony)
    {
        foreach (var method in harmony.GetPatchedMethods())
        {
            SylvieDebug.Message($"[SylvieMod] - Patched: {method.DeclaringType?.Name}.{method.Name}");
        }
    }
}
