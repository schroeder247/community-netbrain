// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using System.Text.Json;

namespace Community.NetBrain.PowerShell;

/// <summary>Turns what a command's work can fail with into one PowerShell error record.</summary>
internal static class NetBrainErrors
{
    /// <summary>Answers whether <paramref name="exception"/> is a failure a command reports as an error record.</summary>
    public static bool IsReportable(Exception exception) => exception is NetBrainApiException or NetBrainVersionException or NetBrainNotFoundException
        or HttpRequestException or TimeoutException or ArgumentException or InvalidOperationException or InvalidDataException
        or JsonException or NotSupportedException;

    public static ErrorRecord Record(Exception exception, object? target)
    {
        (string id, ErrorCategory category) = exception switch
        {
            NetBrainApiException api => ("NetBrainRefused." + api.Kind, api.Kind switch
            {
                NetBrainApiErrorKind.NotFound => ErrorCategory.ObjectNotFound,
                NetBrainApiErrorKind.Validation => ErrorCategory.InvalidArgument,
                NetBrainApiErrorKind.AlreadyExists => ErrorCategory.ResourceExists,
                NetBrainApiErrorKind.LoginFailed or NetBrainApiErrorKind.InvalidToken => ErrorCategory.AuthenticationError,
                NetBrainApiErrorKind.Permission => ErrorCategory.PermissionDenied,
                NetBrainApiErrorKind.Busy => ErrorCategory.ResourceBusy,
                NetBrainApiErrorKind.NotEnabled => ErrorCategory.NotEnabled,
                _ => ErrorCategory.ProtocolError,
            }),
            NetBrainVersionException => ("NetBrainVersion", ErrorCategory.NotImplemented),
            NetBrainNotFoundException => ("NetBrainNotFound", ErrorCategory.ObjectNotFound),
            HttpRequestException => ("NetBrainUnreachable", ErrorCategory.ConnectionError),
            TimeoutException => ("NetBrainTimeout", ErrorCategory.OperationTimeout),
            ArgumentException => ("NetBrainArgument", ErrorCategory.InvalidArgument),
            InvalidDataException or JsonException => ("NetBrainReply", ErrorCategory.InvalidData),
            NotSupportedException => ("NetBrainNotSupported", ErrorCategory.NotImplemented),
            _ => ("NetBrainFailed", ErrorCategory.InvalidOperation),
        };
        return new ErrorRecord(exception, id, category, target);
    }
}
