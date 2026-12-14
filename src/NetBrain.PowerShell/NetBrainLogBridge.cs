// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Microsoft.Extensions.Logging;

namespace Community.NetBrain.PowerShell;

/// <summary>
/// Routes the SDK's log records to the PowerShell streams of the command that caused them: Information to Verbose,
/// Debug and Trace to Debug, Warning and above to Warning. A record with no running command is dropped, never written
/// to the console.
/// </summary>
internal sealed class NetBrainLogBridge : ILoggerProvider, ILogger
{
    public static readonly NetBrainLogBridge Instance = new();

    public ILogger CreateLogger(string categoryName) => this;

    public IDisposable? BeginScope<TState>(TState state)
        where TState : notnull => null;

    public bool IsEnabled(LogLevel logLevel) => logLevel != LogLevel.None && NetBrainPipeline.Current is not null;

    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
    {
        ArgumentNullException.ThrowIfNull(formatter);
        if (NetBrainPipeline.Current is not { } pipeline) return;
        string message = formatter(state, exception);
        pipeline.Post(logLevel switch
        {
            LogLevel.Trace or LogLevel.Debug => cmdlet => cmdlet.WriteDebug(message),
            LogLevel.Information => cmdlet => cmdlet.WriteVerbose(message),
            _ => cmdlet => cmdlet.WriteWarning(message),
        });
    }

    public void Dispose()
    {
    }
}
