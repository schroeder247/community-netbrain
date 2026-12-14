// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Discovery;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets discovery tasks.</para>
/// <para type="description">-Name filters, wildcards allowed.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBDiscoveryTask")]
[OutputType(typeof(NetBrainDiscoveryTask))]
public sealed class GetNBDiscoveryTaskCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The task name; wildcards allowed.</para></summary>
    [Parameter(Position = 0)]
    [SupportsWildcards]
    public string? Name { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        WildcardPattern? pattern = Name is null ? null : new WildcardPattern(Name, WildcardOptions.IgnoreCase);
        _ = TryWriteEach(ct => Service.Discovery.GetAllAsync(ct), t => pattern?.IsMatch(t.Name) ?? true, Server);
    }
}
