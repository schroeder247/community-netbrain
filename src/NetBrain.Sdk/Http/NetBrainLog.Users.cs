// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Microsoft.Extensions.Logging;

namespace Community.NetBrain.Http;

// The log events of the user, role, device access and external authentication calls: ids 1300–1399.
internal static partial class NetBrainLog
{
    [LoggerMessage(1300, LogLevel.Information, "NetBrain answered {Method} {Endpoint} with HTTP 404; sending it once more as {Corrected}, the corrected spelling (docs/upstream-defects.md, NB-API-004)")]
    public static partial void ExternalAuthenticationRespelled(ILogger logger, string method, string endpoint, string corrected);

    [LoggerMessage(1301, LogLevel.Information, "NetBrain answered DELETE {Endpoint} with HTTP 404; sending it once more as {Alone}, the form of 7.1a1 and 8.0")]
    public static partial void UserDeleteByNameAlone(ILogger logger, string endpoint, string alone);
}
