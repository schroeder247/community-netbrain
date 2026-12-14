// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Microsoft.Extensions.Logging;

namespace Community.NetBrain.Http;

internal static partial class NetBrainLog
{
    [LoggerMessage(1900, LogLevel.Debug, "TAF task {Task} is {Status}")]
    public static partial void TafTaskPolled(ILogger logger, string task, string status);

    [LoggerMessage(1901, LogLevel.Debug, "TAF Lite task {Task} is {Status}")]
    public static partial void TafLiteTaskPolled(ILogger logger, string task, string status);
}
