// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Microsoft.Extensions.Logging;

namespace Community.NetBrain.Http;

/// <summary>The tenant and domain management events, ids 1500–1599.</summary>
internal static partial class NetBrainLog
{
    [LoggerMessage(1500, LogLevel.Information, "NetBrain answered {Method} {Endpoint} with HTTP 404; sending it once more as {Retried}, the path R10 and R10.0a document for it")]
    public static partial void TenantCallMoved(ILogger logger, string method, string endpoint, string retried);
}
