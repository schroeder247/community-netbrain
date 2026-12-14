// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Microsoft.Extensions.Logging;

namespace Community.NetBrain.Http;

/// <summary>The Tune Devices Access events, ids 1700–1799.</summary>
internal static partial class NetBrainLog
{
    [LoggerMessage(1700, LogLevel.Debug, "Tune task {Task} is {Status}")]
    public static partial void TunePolled(ILogger logger, string task, string status);
}
