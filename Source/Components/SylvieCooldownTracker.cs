// SPDX-FileCopyrightText: 2026 baobaolaodie
// SPDX-License-Identifier: GPL-3.0-only

#nullable enable
using Verse;
using Verse.AI;
using RimWorld;
using System.Collections.Generic;

namespace SylvieMod;

/// <summary>
/// Component that tracks ranged weapon cooldown state for Sylvie pawns.
/// Provides cooldown progress tracking and animation state calculation.
/// </summary>
public class SylvieCooldownTracker : ThingComp
{
    #region Constants

    /// <summary>
    /// Threshold for sweat frame 1 (0-33% progress).
    /// </summary>
    private const float SweatFrame1Threshold = 0.33f;

    /// <summary>
    /// Threshold for sweat frame 2 (33-66% progress).
    /// </summary>
    private const float SweatFrame2Threshold = 0.66f;

    /// <summary>
    /// Number of bullet animation cycles.
    /// </summary>
    private const int BulletAnimationCycles = 5;

    /// <summary>
    /// Threshold for bullet insert frame 1 (0-25% of cycle).
    /// </summary>
    private const float InsertFrame1Threshold = 0.25f;

    /// <summary>
    /// Threshold for bullet insert frame 2 (25-50% of cycle).
    /// </summary>
    private const float InsertFrame2Threshold = 0.50f;

    /// <summary>
    /// Threshold for bullet insert frame 3 (50-75% of cycle).
    /// </summary>
    private const float InsertFrame3Threshold = 0.75f;

    /// <summary>
    /// Maximum bullet count to display.
    /// </summary>
    private const int MaxBulletCount = 5;

    #endregion

    #region Fields

    private Pawn? cachedPawn;
    private int cooldownStartTick = -1;
    private int totalCooldownTicks = 0;
    private Verb? lastVerb;

    // CE 专用冷却起点/总时长；运行时缓存，不写存档。
    private Verb? ceLastVerb;
    private int ceLastTicksLeft = -1;
    private int ceTotalCooldownTicks;
    private int lastReloadLogBucket = -1;

    private static readonly Dictionary<Pawn, SylvieCooldownTracker> Trackers = new Dictionary<Pawn, SylvieCooldownTracker>();

    #endregion

    #region Properties

    /// <summary>
    /// Gets the parent pawn, using cached value if available.
    /// </summary>
    public Pawn Pawn => cachedPawn ??= (parent as Pawn)!;

    /// <summary>
    /// Checks if the pawn is currently in ranged weapon cooldown.
    /// </summary>
    public bool IsInRangedCooldown
    {
        get
        {
            var stance = Pawn.stances?.curStance as Stance_Cooldown;
            if (stance == null) return false;

            Verb? verb = stance.verb;
            if (verb == null) return false;

            if (verb.state == VerbState.Bursting) return false;

            if (verb.verbProps.IsMeleeAttack) return false;

            return true;
        }
    }

    /// <summary>
    /// Gets the current cooldown progress (0.0 to 1.0).
    /// </summary>
    public float CooldownProgress
    {
        get
        {
            var stance = Pawn.stances?.curStance as Stance_Cooldown;
            if (stance == null || stance.verb == null)
                return 0f;

            Verb verb = stance.verb;
            int ticksLeft = stance.ticksLeft;

            // CE 武器的冷却总长由 CE 运行时决定；用每次冷却起始的 ticksLeft 锁定总长。
            if (SylvieCeCompat.IsCeRangedVerb(verb))
            {
                if (ceLastVerb != verb || ticksLeft > ceLastTicksLeft)
                    ceTotalCooldownTicks = ticksLeft;

                ceLastVerb = verb;
                ceLastTicksLeft = ticksLeft;

                SylvieCeLog.Once("cooldown",
                    $"cooldown verb={verb.GetType().FullName} ticksLeft={ticksLeft} total={ceTotalCooldownTicks}");

                if (ceTotalCooldownTicks <= 0)
                    return 1f;

                int ceElapsedTicks = ceTotalCooldownTicks - ticksLeft;
                return (float)ceElapsedTicks / ceTotalCooldownTicks;
            }

            // 原版/非 CE：保持既有逻辑不变
            // 当 lastVerb 为 null（存档加载后）或 verb 改变时，重新初始化
            if (lastVerb != verb)
            {
                lastVerb = verb;
                // 只有在 totalCooldownTicks 未设置或需要重置时才更新
                // 使用当前的 ticksLeft 作为总冷却时间的估计
                if (totalCooldownTicks <= 0 || ticksLeft > totalCooldownTicks)
                {
                    totalCooldownTicks = ticksLeft;
                }
            }

            if (totalCooldownTicks <= 0)
                return 1f;

            int elapsedTicks = totalCooldownTicks - ticksLeft;
            return (float)elapsedTicks / totalCooldownTicks;
        }
    }

    /// <summary>
    /// 当前是否是 CE 远程武器的冷却（用于区分 CE 冷却和 CE reload）。
    /// </summary>
    public bool IsCeRangedCooldown
    {
        get
        {
            var stance = Pawn.stances?.curStance as Stance_Cooldown;
            return stance != null && SylvieCeCompat.IsCeRangedVerb(stance.verb);
        }
    }

    /// <summary>
    /// 当前是否处于 CE 的装填 job（JobDriver_Reload）。
    /// </summary>
    public bool IsInCeReload => SylvieCeCompat.IsCeReloadDriver(Pawn.jobs?.curDriver);

    /// <summary>
    /// CE reload 汗水循环帧（30 ticks/帧，1..3），仅 CE reload 使用。
    /// </summary>
    public int GetCeReloadSweatFrame()
    {
        JobDriver? driver = Pawn.jobs?.curDriver;
        if (!SylvieCeCompat.IsCeReloadDriver(driver))
            return 1;

        Toil? toil = SylvieCeCompat.GetCurrentToil(driver!);
        if (toil == null)
            return 1;

        int total = toil.defaultDuration;
        if (total <= 0)
            return 1;

        int ticksLeft = SylvieAnimationHelper.GetPrivateFieldValue<int>(driver!, "ticksLeftThisToil");
        int elapsed = total - ticksLeft;
        if (elapsed < 0) elapsed = 0;

        return 1 + (elapsed / 30) % 3;
    }

    /// <summary>
    /// CE 装填进度（0-1），来自当前 reload toil 的 defaultDuration / ticksLeftThisToil。
    /// </summary>
    public float CeReloadProgress
    {
        get
        {
            JobDriver? driver = Pawn.jobs?.curDriver;
            if (!SylvieCeCompat.IsCeReloadDriver(driver))
                return 0f;

            Toil? toil = SylvieCeCompat.GetCurrentToil(driver!);
            if (toil == null)
                return 0f;

            int total = toil.defaultDuration;
            if (total <= 0)
                return 1f;

            int ticksLeft = SylvieAnimationHelper.GetPrivateFieldValue<int>(driver!, "ticksLeftThisToil");
            float progress = 1f - (float)ticksLeft / total;

            if (progress < 0f) progress = 0f;
            if (progress > 1f) progress = 1f;

            int bucket = (int)(progress * 10);
            if (bucket != lastReloadLogBucket)
            {
                lastReloadLogBucket = bucket;
                SylvieDebug.Message($"[SylvieCE] reload driver={driver!.GetType().FullName} toil={toil.GetType().Name} total={total} left={ticksLeft} progress={progress:F2}");
            }

            return progress;
        }
    }

    #endregion

    #region Static Methods

    /// <summary>
    /// Gets the tracker for the specified pawn.
    /// </summary>
    /// <param name="pawn">The pawn to get tracker for</param>
    /// <returns>The tracker instance, or null if not found</returns>
    public static SylvieCooldownTracker? GetTracker(Pawn pawn)
    {
        if (Trackers.TryGetValue(pawn, out var tracker))
            return tracker;

        tracker = pawn.GetComp<SylvieCooldownTracker>();
        if (tracker != null)
            Trackers[pawn] = tracker;

        return tracker;
    }

    /// <summary>
    /// 清理追踪器缓存。
    /// 应在游戏重置时调用。
    /// </summary>
    public static void ClearTrackers()
    {
        Trackers.Clear();
    }

    #endregion

    #region Animation State Methods

    /// <summary>
    /// Gets the current sweat animation frame (1-3) based on cooldown progress.
    /// </summary>
    /// <returns>Sweat frame number (1, 2, or 3)</returns>
    public int GetSweatFrame()
        => GetSweatFrame(CooldownProgress);

    /// <summary>
    /// 按任意进度取得汗水帧（CE reload 复用同一套阈值）。
    /// </summary>
    public int GetSweatFrame(float progress)
    {
        if (progress < 0f) progress = 0f;
        if (progress > 1f) progress = 1f;

        if (progress < SweatFrame1Threshold) return 1;
        if (progress < SweatFrame2Threshold) return 2;
        return 3;
    }

    /// <summary>
    /// Gets the current bullet animation state.
    /// </summary>
    /// <returns>Tuple containing insert frame (0-3) and bullet count (1-5)</returns>
    public (int insertFrame, int bulletCount) GetBulletAnimationState()
        => GetBulletAnimationState(CooldownProgress);

    public (int insertFrame, int bulletCount) GetBulletAnimationState(float progress)
        => GetBulletAnimationState(progress, BulletAnimationCycles);

    /// <summary>
    /// 按任意进度/循环数计算弹匣/子弹动画状态。
    /// </summary>
    public (int insertFrame, int bulletCount) GetBulletAnimationState(float progress, int cycles)
    {
        if (cycles <= 0)
            cycles = 1;

        if (progress < 0f) progress = 0f;
        if (progress > 1f) progress = 1f;

        int cycle = (int)(progress * cycles);
        if (cycle >= cycles) cycle = cycles - 1;

        float cycleProgress = (progress * cycles) - cycle;

        int insertFrame = CalculateInsertFrame(cycleProgress);
        int bulletCount = CalculateBulletCount(cycle);

        return (insertFrame, bulletCount);
    }

    /// <summary>
    /// Calculates the insert frame based on cycle progress.
    /// </summary>
    private int CalculateInsertFrame(float cycleProgress)
    {
        if (cycleProgress < InsertFrame1Threshold) return 1;
        if (cycleProgress < InsertFrame2Threshold) return 2;
        if (cycleProgress < InsertFrame3Threshold) return 3;
        return 0;
    }

    /// <summary>
    /// Calculates the bullet count based on current cycle.
    /// </summary>
    private int CalculateBulletCount(int cycle)
    {
        int bulletCount = cycle + 1;
        if (bulletCount > MaxBulletCount) bulletCount = MaxBulletCount;
        return bulletCount;
    }

    #endregion

    #region Component Lifecycle

    /// <summary>
    /// Called every tick. Resets cooldown state when not in cooldown.
    /// </summary>
    public override void CompTick()
    {
        base.CompTick();

        if (!IsInRangedCooldown)
        {
            cooldownStartTick = -1;
            lastVerb = null;
            ceLastVerb = null;
            ceLastTicksLeft = -1;
            ceTotalCooldownTicks = 0;
        }
    }

    #endregion

    #region Save Compatibility

    /// <summary>
    /// 序列化/反序列化组件数据。
    /// </summary>
    public override void PostExposeData()
    {
        base.PostExposeData();
        Scribe_Values.Look(ref cooldownStartTick, "cooldownStartTick", -1);
        Scribe_Values.Look(ref totalCooldownTicks, "totalCooldownTicks", 0);
        // lastVerb 是运行时缓存，不需要序列化
    }

    #endregion
}
