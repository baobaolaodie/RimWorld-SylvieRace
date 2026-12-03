// SPDX-FileCopyrightText: 2026 baobaolaodie
// SPDX-License-Identifier: GPL-3.0-only

#nullable enable
using Verse;

namespace SylvieMod;

/// <summary>
/// 玩家 Release 也需要保留的少量 Info。
/// 只用于启动/CE 模式、存档迁移等低频、可排障事实；不要放逐 Pawn/逐 tick 日志。
/// </summary>
public static class SylvieLog
{
    public static void Info(string message)
    {
        Log.Message(message);
    }
}
