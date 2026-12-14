// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Sets one attribute of a device's module.</para>
/// <para type="description">Pipe modules from Get-NBDeviceModule; the slot name cannot be set.</para>
/// </summary>
[Cmdlet(VerbsCommon.Set, "NBDeviceModuleAttribute", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(void))]
public sealed class SetNBDeviceModuleAttributeCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The device.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    public string Hostname { get; set; } = string.Empty;

    /// <summary><para type="description">The module's full name.</para></summary>
    [Parameter(Mandatory = true, Position = 1, ValueFromPipelineByPropertyName = true)]
    [Alias("Name", "ModuleName")]
    public string Module { get; set; } = string.Empty;

    /// <summary><para type="description">The attribute, such as descr or a customized attribute.</para></summary>
    [Parameter(Mandatory = true, Position = 2)]
    [Alias("AttributeName")]
    public string Attribute { get; set; } = string.Empty;

    /// <summary><para type="description">The value.</para></summary>
    [Parameter(Mandatory = true, Position = 3)]
    [AllowEmptyString]
    public string Value { get; set; } = string.Empty;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        string target = Hostname + " " + Module;
        if (!ShouldProcess(target, "Set attribute " + Attribute + " to '" + Value + "'")) return;
        _ = TryRun(ct => Service.Modules.SetAttributeAsync(Hostname, Module, Attribute, Value, ct), target);
    }
}
