// SPDX-FileCopyrightText: 2026 baobaolaodie
// SPDX-License-Identifier: GPL-3.0-only

#nullable enable
using System.Reflection;
using Verse;
using Verse.AI;

namespace SylvieMod;

/// <summary>
/// CE 探测与运行时判断。通过程序集/包名判断，避免硬引用 CE 程序集。
/// </summary>
public static class SylvieCeCompat
{
    /// <summary>
    /// Combat Extended 的 packageId。
    /// </summary>
    public const string CePackageId = "CETeam.CombatExtended";

    /// <summary>
    /// Steam 版 CE 的 packageId（1.6 常见）。
    /// </summary>
    public const string CeSteamPackageId = "CETeam.CombatExtended_Steam";

    private static readonly PropertyInfo? CurToilProperty = typeof(JobDriver)
        .GetProperty("CurToil", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);

    /// <summary>
    /// CE 是否处于激活状态。
    /// </summary>
    private static bool? ceActive;

    public static bool IsCeActive
    {
        get
        {
            bool active = ModsConfig.IsActive(CePackageId)
                || ModsConfig.IsActive(CeSteamPackageId);
            if (ceActive != active)
            {
                // 延迟到首次真正判定时输出，避免 HarmonyInit 阶段 ModsConfig 尚未就绪。
                if (active)
                    SylvieLog.Info("[SylvieMod] Combat Extended animation clock enabled");
                SylvieDebug.Message($"[SylvieCE] active={active}");
                ceActive = active;
            }
            return active;
        }
    }

    /// <summary>
    /// 判断当前 Verb 是否来自 CE（包括 CE 接管后的原版远程武器）。
    /// </summary>
    public static bool IsCeRangedVerb(Verb? verb)
    {
        if (verb == null || !IsCeActive)
            return false;

        string asm = verb.GetType().Assembly.GetName().Name;
        SylvieCeLog.Once("verb:" + verb.GetType().FullName + ":" + asm,
            $"verb={verb.GetType().FullName} asm={asm} warmup={verb.WarmupTime} props={verb.verbProps.warmupTime}");

        return asm == "CombatExtended";
    }

    /// <summary>
    /// 判断当前 JobDriver 是否是 CE 的装填 driver。
    /// </summary>
    public static bool IsCeReloadDriver(JobDriver? driver)
    {
        if (driver == null || !IsCeActive)
            return false;

        string asm = driver.GetType().Assembly.GetName().Name;
        SylvieCeLog.Once("driver:" + driver.GetType().FullName + ":" + asm,
            $"driver={driver.GetType().FullName} asm={asm}");

        return asm == "CombatExtended"
            && driver.GetType().Name == "JobDriver_Reload";
    }

    /// <summary>
    /// 读取 JobDriver.CurToil（1.7 中为 protected，不能直接访问）。
    /// </summary>
    public static Toil? GetCurrentToil(JobDriver driver)
        => CurToilProperty?.GetValue(driver) as Toil;
}
