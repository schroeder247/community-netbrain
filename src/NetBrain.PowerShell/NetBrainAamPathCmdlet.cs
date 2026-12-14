// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Aam;

namespace Community.NetBrain.PowerShell;

/// <summary>The base of the commands that define an application path: its name, endpoints, ports, protocol and options.</summary>
public abstract class NetBrainAamPathCmdlet : NetBrainAamCmdlet
{
    private protected NetBrainAamPathCmdlet()
    {
    }

    /// <summary><para type="description">The path's name.</para></summary>
    [Parameter(Mandatory = true)]
    public string Name { get; set; } = string.Empty;

    /// <summary><para type="description">The source: a device or an address.</para></summary>
    [Parameter(Mandatory = true)]
    public string Source { get; set; } = string.Empty;

    /// <summary><para type="description">The destination: a device or an address.</para></summary>
    [Parameter(Mandatory = true)]
    public string Destination { get; set; } = string.Empty;

    /// <summary><para type="description">The source port, needed for TCP and UDP.</para></summary>
    [Parameter]
    public string? SourcePort { get; set; }

    /// <summary><para type="description">The destination port.</para></summary>
    [Parameter]
    public string? DestinationPort { get; set; }

    /// <summary><para type="description">The protocol, such as IPv4 (NetBrain's default is IP).</para></summary>
    [Parameter]
    public string? Protocol { get; set; }

    /// <summary><para type="description">A multicast group: the path is then multicast.</para></summary>
    [Parameter]
    public string? Group { get; set; }

    /// <summary><para type="description">Advanced options, as a hashtable: DebugMode, ContinueWhenDeniedByAcl, ContinueWhenDeniedByPolicy, L3ActivePath, UseCommandsWithArguments, EnablePathFixup, ExpertSettings, UseSettingType.</para></summary>
    [Parameter]
    [NetBrainRecordTransformation(typeof(NetBrainAamPathOptions))]
    public NetBrainAamPathOptions? Option { get; set; }

    /// <summary>Gets the path as the SDK takes it.</summary>
    private protected NetBrainAamPathDefinition Definition => new()
    {
        Name = Name,
        Source = Source,
        Destination = Destination,
        SourcePort = SourcePort,
        DestinationPort = DestinationPort,
        ProtocolKeyword = Protocol,
        RoutingScheme = Group is null ? null : NetBrainAamRoutingScheme.Multicast,
        Group = Group,
        Options = Option,
    };
}
