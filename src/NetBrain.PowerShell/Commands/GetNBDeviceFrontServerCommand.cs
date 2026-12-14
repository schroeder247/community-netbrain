// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Devices;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets the front server that reaches a device.</para>
/// <para type="description">Pipe devices from Get-NBDevice.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBDeviceFrontServer")]
[OutputType(typeof(NetBrainDeviceFrontServer))]
public sealed class GetNBDeviceFrontServerCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The device.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    public string Hostname { get; set; } = string.Empty;

    /// <inheritdoc/>
    protected override void ProcessRecord() => _ = TryWrite(ct => Service.Devices.GetFrontServerAsync(Hostname, ct), Hostname);
}
