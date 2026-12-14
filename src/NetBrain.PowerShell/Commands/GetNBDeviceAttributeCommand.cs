// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets a device's attributes as one object, one property per attribute.</para>
/// <para type="description">-Name gets a single attribute.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBDeviceAttribute")]
[OutputType(typeof(PSObject))]
public sealed class GetNBDeviceAttributeCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The device.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    public string Hostname { get; set; } = string.Empty;

    /// <summary><para type="description">One attribute, such as vendor or a customized attribute.</para></summary>
    [Parameter(Position = 1)]
    [Alias("AttributeName")]
    public string? Name { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord() => _ = TryWrite(async ct =>
    {
        var attributes = await Service.Devices.GetAttributesAsync(Hostname, Name, ct).ConfigureAwait(false);
        return NetBrainPowerShellJson.Object(attributes.Attributes, new KeyValuePair<string, object?>("Hostname", attributes.Hostname));
    }, Hostname);
}
