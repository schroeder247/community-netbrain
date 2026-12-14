// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Microsoft.Extensions.Logging;

namespace Community.NetBrain.Http;

internal static partial class NetBrainLog
{
    [LoggerMessage(2000, LogLevel.Debug, "Change Analysis export {Task} has processed {Processed} of {Total} files")]
    public static partial void ChangeAnalysisPolled(ILogger logger, string task, int processed, int total);
}
