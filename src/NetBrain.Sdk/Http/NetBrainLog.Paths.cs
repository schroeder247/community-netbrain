// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Microsoft.Extensions.Logging;

namespace Community.NetBrain.Http;

/// <summary>The log events of paths, maps and triggered diagnoses, ids 1200–1299.</summary>
internal static partial class NetBrainLog
{
    [LoggerMessage(1200, LogLevel.Debug, "Path calculation {TaskId} is {Status}")]
    public static partial void PathPolled(ILogger logger, string taskId, string status);

    [LoggerMessage(1201, LogLevel.Debug, "Calculating the path with the {Form} body, the form in which the server resolved its gateway")]
    public static partial void PathBodyForm(ILogger logger, string form);

    [LoggerMessage(1202, LogLevel.Warning, "NetBrain refused {Method} {Endpoint}: {Error}")]
    public static partial void TriggerRefused(ILogger logger, string method, string endpoint, string error);

    [LoggerMessage(1203, LogLevel.Debug, "Path calculation {TaskId} started")]
    public static partial void PathStarted(ILogger logger, string taskId);

    [LoggerMessage(1204, LogLevel.Information, "Using gateway {Gateway}, the first of {Count} NetBrain resolved for {Source}")]
    public static partial void PathGatewayChosen(ILogger logger, string gateway, int count, string source);
}
