// SPDX-FileCopyrightText: 2026 baobaolaodie
// SPDX-License-Identifier: GPL-3.0-only

#nullable enable
using System;
using System.Collections.Generic;
using Verse;

namespace SylvieMod;

/// <summary>
/// 集中管理 Sylvie 种族的所有 ThingComp 组件注册。
/// 提供统一的组件注册、查询和管理功能。
/// </summary>
public static class SylvieComponentRegistry
{
    #region Component Type Registry

    /// <summary>
    /// Sylvie 种族需要的所有 ThingComp 类型列表。
    /// 新增组件时只需在此添加类型即可。
    /// </summary>
    private static readonly List<Type> RegisteredComponentTypes = new()
    {
        typeof(SylvieAimingTracker),
        typeof(SylvieCooldownTracker),
        typeof(SylvieCooldownOverlayComp),
        typeof(SylvieCatEarComp)
    };

    #endregion

    #region Public API

    /// <summary>
    /// 获取所有注册的组件类型列表。
    /// </summary>
    public static IReadOnlyList<Type> GetRegisteredComponentTypes() => RegisteredComponentTypes.AsReadOnly();

    /// <summary>
    /// 为指定的 Pawn 注册所有缺失的 Sylvie 组件。
    /// </summary>
    /// <param name="pawn">目标 Pawn</param>
    public static void RegisterAllComponents(Pawn pawn)
    {
        if (pawn == null)
        {
            Log.Warning("[SylvieMod] RegisterAllComponents called with null pawn");
            return;
        }
        if (!SylvieDefNames.IsSylvieRace(pawn))
        {
            Log.Warning($"[SylvieMod] RegisterAllComponents called for non-Sylvie pawn: {pawn.LabelShort}");
            return;
        }

        SylvieDebug.Message($"[SylvieMod] Registering components for {pawn.LabelShort}, current comp count: {pawn.AllComps.Count}");

        foreach (var compType in RegisteredComponentTypes)
        {
            RegisterComponentIfMissing(pawn, compType);
        }

        SylvieDebug.Message($"[SylvieMod] Finished registering components for {pawn.LabelShort}, new comp count: {pawn.AllComps.Count}");

        // 组件可能晚于 render tree 初始化；这里重建一次，确保 CatEar 等
        // CompRenderNodes 进入树中。每只希尔薇只在生成/读档时执行一次，
        // 不在研究/瞄准的渲染路径里做，避免影响 FA。
        pawn.Drawer?.renderer?.renderTree?.SetDirty();
    }

    /// <summary>
    /// 检查指定类型是否已注册为 Sylvie 组件。
    /// </summary>
    public static bool IsRegisteredComponentType(Type type)
    {
        return RegisteredComponentTypes.Contains(type);
    }

    /// <summary>
    /// 清理缓存。
    /// 应在游戏重置时调用。
    /// </summary>
    public static void ClearCache()
    {
        // 此组件没有需要清理的静态缓存
        // 方法保留用于接口一致性
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// 如果指定组件不存在，则为 Pawn 注册该组件。
    /// </summary>
    private static void RegisterComponentIfMissing(Pawn pawn, Type compType)
    {
        if (HasComponent(pawn, compType))
        {
            SylvieDebug.Message($"[SylvieMod] Component {compType.Name} already exists on {pawn.LabelShort}");
            return;
        }

        try
        {
            // 使用 Activator 创建组件实例
            var newComp = (ThingComp)Activator.CreateInstance(compType);
            newComp.parent = pawn;
            
            // 初始化组件
            newComp.Initialize(null);
            
            // 添加到 Pawn 的组件列表
            pawn.AllComps.Add(newComp);
            
            SylvieDebug.Message($"[SylvieMod] Successfully registered component {compType.Name} on {pawn.LabelShort}");
        }
        catch (Exception ex)
        {
            Log.Error($"[SylvieMod] Failed to register component {compType.Name}: {ex.Message}");
        }
    }

    /// <summary>
    /// 检查 Pawn 是否已拥有指定类型的组件。
    /// </summary>
    private static bool HasComponent(Pawn pawn, Type compType)
    {
        foreach (var comp in pawn.AllComps)
        {
            // 使用 Name 进行类型匹配，避免序列化后的类型不匹配问题
            if (comp.GetType().Name == compType.Name)
            {
                SylvieDebug.Message($"[SylvieMod] Found existing component {compType.Name} on {pawn.LabelShort}");
                return true;
            }
        }
        return false;
    }

    #endregion
}
