// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Devices;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets a device's configuration as NetBrain last retrieved it.</para>
/// <para type="description">The Configuration property holds the text; RetrievedAt says when.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBDeviceConfiguration")]
[OutputType(typeof(NetBrainDeviceConfiguration))]
public sealed class GetNBDeviceConfigurationCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The device.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    public string Hostname { get; set; } = string.Empty;

    /// <inheritdoc/>
    protected override void ProcessRecord() => _ = TryWrite(ct => Service.Devices.GetConfigurationAsync(Hostname, ct), Hostname);
}
