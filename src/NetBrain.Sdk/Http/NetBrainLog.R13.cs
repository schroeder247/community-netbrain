// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Microsoft.Extensions.Logging;

namespace Community.NetBrain.Http;

internal static partial class NetBrainLog
{
    [LoggerMessage(2001, LogLevel.Debug, "NetBrain Download library {Library} is {Activity}")]
    public static partial void DownloadLibraryPolled(ILogger logger, string library, string activity);

    [LoggerMessage(2002, LogLevel.Debug, "Assessment Library task {Task} is {Status}")]
    public static partial void AssessmentTaskPolled(ILogger logger, string task, string status);

    [LoggerMessage(2003, LogLevel.Debug, "Plugin run {Execution} is {Status}")]
    public static partial void PluginRunPolled(ILogger logger, string execution, string status);
}
