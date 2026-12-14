// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Microsoft.Extensions.Logging;

namespace Community.NetBrain.Http;

/// <summary>The Shared Device Settings events, ids 1600–1699.</summary>
internal static partial class NetBrainLog
{
    [LoggerMessage(1600, LogLevel.Information, "NetBrain has no device for {Count} of the names asked for: {Names}")]
    public static partial void DeviceSettingsNotFound(ILogger logger, int count, string names);
}
