// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Lists this session's NetBrain connections.</para>
/// <para type="description">With -Current, only the one commands use when -Connection is left out.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBConnection")]
[OutputType(typeof(NetBrainConnection))]
public sealed class GetNBConnectionCommand : NetBrainCmdlet
{
    /// <summary><para type="description">Only the current connection.</para></summary>
    [Parameter]
    public SwitchParameter Current { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (Current)
        {
            if (Context.Current is { } current) WriteObject(current);
            return;
        }
        foreach (NetBrainConnection connection in Context.Connections) WriteObject(connection);
    }
}
