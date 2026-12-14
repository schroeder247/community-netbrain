// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Diagnostics.CodeAnalysis;
using System.Management.Automation;
using Community.NetBrain.Services;

namespace Community.NetBrain.PowerShell;

/// <summary>
/// The base of commands that talk to a connected server: <c>-Connection</c> (a connection or its name; the current one
/// when left out). A connection made with <c>-SessionPerCommand</c> signs out when the command ends, stopped or not.
/// </summary>
public abstract class NetBrainServerCmdlet : NetBrainCmdlet, IDisposable
{
    private NetBrainConnection? _used;

    private protected NetBrainServerCmdlet()
    {
    }

    /// <summary>
    /// <para type="description">The connection to use: an object from Connect-NBServer, or its name. The current connection when left out.</para>
    /// </summary>
    [Parameter]
    [Alias("Session")]
    [NetBrainConnectionTransformation]
    [ArgumentCompleter(typeof(NetBrainConnectionCompleter))]
    public NetBrainConnection? Connection { get; set; }

    /// <summary>Gets the connection this command uses.</summary>
    private protected NetBrainConnection Server => _used ??= Connection ?? Context.Current
        ?? throw new PSInvalidOperationException("No NetBrain server is connected; run Connect-NBServer first, or pass -Connection.");

    /// <summary>Gets the service of the connection's release family.</summary>
    private protected NetBrainService Service => Server.Service;

    /// <summary>Answers the connection's service as <typeparamref name="TService"/>, or writes why the server's release lacks it.</summary>
    private protected TService? Require<TService>(string what)
        where TService : NetBrainService
    {
        if (Service is TService service) return service;
        WriteError(new ErrorRecord(new NetBrainVersionException(what + " needs " + typeof(TService).Name.Replace("NetBrain", string.Empty, StringComparison.Ordinal)
            .Replace("Service", string.Empty, StringComparison.Ordinal) + " or later; " + Server.Name + " is on " + Server.ServiceVersion + "."),
            "NetBrainVersion", ErrorCategory.NotImplemented, Server));
        return null;
    }

    /// <inheritdoc/>
    protected override void EndProcessing()
    {
        SignOutIfPerCommand();
        base.EndProcessing();
    }

    /// <summary>Signs out a per-command session when the command was stopped before <see cref="EndProcessing"/>.</summary>
    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Signs out a per-command session that is still open.</summary>
    /// <param name="disposing"><see langword="true"/> from <see cref="Dispose()"/>.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (disposing) SignOutIfPerCommand();
    }

    [SuppressMessage("ApiDesign", "RS0030:Do not use banned APIs", Justification = "Dispose is synchronous and runs after a stopped pipeline; the sign-out waits at most five seconds on its own token.")]
    private void SignOutIfPerCommand()
    {
        if (_used is not { SessionPerCommand: true } connection) return;
        _used = null;
        using CancellationTokenSource limit = new(TimeSpan.FromSeconds(5), TimeProvider.System);
        try
        {
            connection.Client.SignOutAsync(limit.Token).GetAwaiter().GetResult();
        }
        catch (OperationCanceledException)
        {
            // The server did not answer in time; its idle timeout ends the session.
        }
    }
}
