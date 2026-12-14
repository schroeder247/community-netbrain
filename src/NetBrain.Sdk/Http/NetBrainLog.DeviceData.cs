// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Microsoft.Extensions.Logging;

namespace Community.NetBrain.Http;

/// <summary>The device data calls' log events, ids 1400–1499.</summary>
internal static partial class NetBrainLog
{
    [LoggerMessage(1400, LogLevel.Information, "Started a {Topology} topology build, task {TaskId}")]
    public static partial void TopologyBuildStarted(ILogger logger, string topology, string taskId);

    [LoggerMessage(1401, LogLevel.Debug, "Topology build {TaskId} is {Status}")]
    public static partial void TopologyBuildPolled(ILogger logger, string taskId, string status);

    [LoggerMessage(1402, LogLevel.Debug, "Benchmark task {Task} is {Status}")]
    public static partial void BenchmarkPolled(ILogger logger, string task, string status);

    [LoggerMessage(1403, LogLevel.Information, "Benchmark task {Task} ran as {RunId} and ended {Status}")]
    public static partial void BenchmarkRunEnded(ILogger logger, string task, string runId, string status);
}
