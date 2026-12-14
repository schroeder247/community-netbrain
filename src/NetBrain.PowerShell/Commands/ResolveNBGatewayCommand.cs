// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Paths;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets the gateways NetBrain resolves for a path's source.</para>
/// <para type="description">Pipe one gateway, unchanged, to Start-NBPathCalculation. To choose the gateway of a client NetBrain cannot resolve, resolve an unused address in the gateway's subnet and pass the client's own address as -Source to Start-NBPathCalculation; resolving the gateway device's own address makes the path start at the gateway.</para>
/// </summary>
[Cmdlet(VerbsDiagnostic.Resolve, "NBGateway")]
[OutputType(typeof(NetBrainPathGateway))]
public sealed class ResolveNBGatewayCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The source's IP address or hostname.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true)]
    [Alias("IpOrHost", "Hostname")]
    public string Source { get; set; } = string.Empty;

    /// <inheritdoc/>
    protected override void ProcessRecord() => _ = TryWriteEach(ct => Service.Paths.ResolveGatewaysAsync(Source, ct), target: Source);
}
