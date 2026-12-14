// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Microsoft.Extensions.Logging;

namespace Community.NetBrain.Http;

/// <summary>The Site Management events, ids 1100–1199: site transactions begun, kept alive, committed and ended.</summary>
internal static partial class NetBrainLog
{
    [LoggerMessage(1100, LogLevel.Debug, "Began a site transaction on {Server}; heartbeat every {HeartbeatInterval}")]
    public static partial void SiteTransactionBegun(ILogger logger, string server, TimeSpan heartbeatInterval);

    [LoggerMessage(1101, LogLevel.Warning, "A site transaction heartbeat to {Server} failed: {Reason}")]
    public static partial void SiteHeartbeatFailed(ILogger logger, string server, string reason);

    [LoggerMessage(1102, LogLevel.Information, "Committed the site transaction on {Server} (site rebuild: {RebuildSite})")]
    public static partial void SiteTransactionCommitted(ILogger logger, string server, bool rebuildSite);

    [LoggerMessage(1103, LogLevel.Debug, "Released NetBrain's site lock on {Server} after the commit")]
    public static partial void SiteTransactionReleased(ILogger logger, string server);

    [LoggerMessage(1104, LogLevel.Information, "Discarded an uncommitted site transaction on {Server}: its changes were dropped")]
    public static partial void SiteTransactionDiscarded(ILogger logger, string server);

    [LoggerMessage(1105, LogLevel.Warning, "Ending the site transaction on {Server} failed: {Reason}; NetBrain drops it 30 seconds after its last call")]
    public static partial void SiteTransactionEndFailed(ILogger logger, string server, string reason);
}
