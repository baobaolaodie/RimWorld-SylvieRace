// SPDX-FileCopyrightText: 2026 baobaolaodie
// SPDX-License-Identifier: GPL-3.0-only

#nullable enable
using System.Diagnostics;
using Verse;

namespace SylvieMod;

/// <summary>
/// 开发日志入口。Release 构建会通过 Conditional 移除所有调用，
/// 玩家日志只保留 Log.Warning / Log.Error。
/// </summary>
public static class SylvieDebug
{
    [Conditional("DEBUG")]
    public static void Message(string message)
    {
        Log.Message(message);
    }
}
