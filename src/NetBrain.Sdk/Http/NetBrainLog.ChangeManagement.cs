// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Microsoft.Extensions.Logging;

namespace Community.NetBrain.Http;

/// <summary>The Change Management events, ids 1800–1899.</summary>
internal static partial class NetBrainLog
{
    [LoggerMessage(1800, LogLevel.Information, "NetBrain answered {Method} {Endpoint} with HTTP 404; sending it once more as {Retried}, the path most of the pages' headings give (docs/upstream-defects.md, NB-API-071)")]
    public static partial void ScheduledTaskPathMoved(ILogger logger, string method, string endpoint, string retried);

    [LoggerMessage(1801, LogLevel.Debug, "Change Management execution {Task} is {Status}")]
    public static partial void ChangeExecutionPolled(ILogger logger, string task, string status);
}
