// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Signs out of a NetBrain server and forgets the connection.</para>
/// <para type="description">Ends the server session now rather than at the server's idle timeout. With -All, every connection of this session.</para>
/// </summary>
[Cmdlet(VerbsCommunications.Disconnect, "NBServer")]
[OutputType(typeof(void))]
public sealed class DisconnectNBServerCommand : NetBrainCmdlet
{
    /// <summary><para type="description">The connection, or its name; the current one when left out.</para></summary>
    [Parameter(Position = 0, ValueFromPipeline = true)]
    [Alias("Session")]
    [NetBrainConnectionTransformation]
    [ArgumentCompleter(typeof(NetBrainConnectionCompleter))]
    public NetBrainConnection? Connection { get; set; }

    /// <summary><para type="description">Disconnects every connection of this session.</para></summary>
    [Parameter]
    public SwitchParameter All { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        IReadOnlyList<NetBrainConnection> targets = All ? Context.Connections : Connection is not null ? [Connection] : Context.Current is { } current ? [current] : [];
        foreach (NetBrainConnection connection in targets)
        {
            Context.Remove(connection);
            _ = TryRun(connection.CloseAsync, connection);
            WriteVerbose("Disconnected " + connection + ".");
        }
    }
}
