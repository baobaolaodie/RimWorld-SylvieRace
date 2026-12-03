// SPDX-FileCopyrightText: 2026 baobaolaodie
// SPDX-License-Identifier: GPL-3.0-only

#nullable enable
using System.Collections.Generic;
using System.Diagnostics;
using Verse;

namespace SylvieMod;

/// <summary>
/// 临时 CE 诊断日志（验证完成后移除）。
/// </summary>
public static class SylvieCeLog
{
    private static readonly HashSet<string> Seen = new();

    [Conditional("DEBUG")]
    public static void Once(string key, string message)
    {
        if (Seen.Add(key))
            SylvieDebug.Message("[SylvieCE] " + message);
    }
}
