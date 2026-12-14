// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Sets one attribute of a device.</para>
/// <para type="description">Supports -WhatIf and -Confirm.</para>
/// </summary>
[Cmdlet(VerbsCommon.Set, "NBDeviceAttribute", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(void))]
public sealed class SetNBDeviceAttributeCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The device.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    public string Hostname { get; set; } = string.Empty;

    /// <summary><para type="description">The attribute, such as loc or a customized attribute.</para></summary>
    [Parameter(Mandatory = true, Position = 1)]
    [Alias("AttributeName")]
    public string Name { get; set; } = string.Empty;

    /// <summary><para type="description">The value.</para></summary>
    [Parameter(Mandatory = true, Position = 2)]
    [AllowEmptyString]
    public string Value { get; set; } = string.Empty;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (!ShouldProcess(Hostname, "Set attribute " + Name + " to '" + Value + "'")) return;
        _ = TryRun(ct => Service.Devices.SetAttributeAsync(Hostname, Name, Value, ct), Hostname);
    }
}
