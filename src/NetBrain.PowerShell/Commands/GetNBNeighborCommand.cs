// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Services;
using Community.NetBrain.Topology;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets devices' neighbor connections by topology (R12 and later).</para>
/// <para type="description">Layer 3 and layer 2 when -TopologyType is left out.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBNeighbor")]
[OutputType(typeof(NetBrainNeighbor))]
public sealed class GetNBNeighborCommand : NetBrainServerCmdlet
{
    private readonly List<string> _hostnames = [];

    /// <summary><para type="description">The devices.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    public string[] Hostname { get; set; } = [];

    /// <summary><para type="description">The topologies.</para></summary>
    [Parameter]
    public NetBrainTopologyType[]? TopologyType { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord() => _hostnames.AddRange(Hostname);

    /// <inheritdoc/>
    protected override void EndProcessing()
    {
        // Piped devices are asked for in one call, as NetBrain takes many hostnames at once.
        if (_hostnames.Count > 0 && Require<NetBrainR12Service>("Get-NBNeighbor") is { } r12)
            _ = TryStream(ct => r12.Topology.EnumerateNeighborsAsync(_hostnames, TopologyType, ct), Server);
        base.EndProcessing();
    }
}
