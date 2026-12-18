// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Services;
using Community.NetBrain.Topology;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets devices' neighbor connections by topology.</para>
/// <para type="description">Layer 3 and layer 2 when -TopologyType is left out. NetBrain documents this call from 8.01; -ExcludeSharedLink needs R12 or later.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBNeighbor")]
[OutputType(typeof(NetBrainNeighbor))]
public sealed class GetNBNeighborCommand : NetBrainServerCmdlet
{
    private readonly List<string> _hostnames = [];

    /// <summary><para type="description">The devices.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true)]
    public string[] Hostname { get; set; } = [];

    /// <summary><para type="description">The topologies.</para></summary>
    [Parameter]
    public NetBrainTopologyType[]? TopologyType { get; set; }

    /// <summary><para type="description">Leaves out the neighbors on the same link in the same medium (R12 and later).</para></summary>
    [Parameter]
    public SwitchParameter ExcludeSharedLink { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord() => _hostnames.AddRange(Hostname);

    /// <inheritdoc/>
    protected override void EndProcessing()
    {
        // Piped devices are asked for in one call, as NetBrain takes many hostnames at once.
        if (_hostnames.Count > 0)
        {
            if (!ExcludeSharedLink.IsPresent)
                _ = TryWriteEach(ct => Service.Topology.GetNeighborsAsync(_hostnames, TopologyType, ct), target: Server);
            else if (Require<NetBrainR12Service>("Get-NBNeighbor -ExcludeSharedLink") is { } r12)
                _ = TryWriteEach(ct => r12.Topology.GetNeighborsAsync(_hostnames, TopologyType, excludeSharedLinks: true, ct), target: Server);
        }
        base.EndProcessing();
    }
}
