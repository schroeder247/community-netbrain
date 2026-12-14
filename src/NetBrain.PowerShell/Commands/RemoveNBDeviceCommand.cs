// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Deletes devices from NetBrain's inventory.</para>
/// <para type="description">By hostname or management address; asks for confirmation unless -Confirm:$false.</para>
/// </summary>
[Cmdlet(VerbsCommon.Remove, "NBDevice", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.High)]
[OutputType(typeof(void))]
public sealed class RemoveNBDeviceCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The devices' hostnames.</para></summary>
    [Parameter(Position = 0, ValueFromPipelineByPropertyName = true)]
    public string[]? Hostname { get; set; }

    /// <summary><para type="description">The devices' management IP addresses.</para></summary>
    [Parameter]
    [Alias("Ip", "MgmtIp")]
    public string[]? ManagementIp { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        string target = string.Join(", ", (Hostname ?? []).Concat(ManagementIp ?? []));
        if (!ShouldProcess(target, "Delete from NetBrain's inventory")) return;
        _ = TryRun(ct => Service.Devices.DeleteAsync(Hostname, ManagementIp, ct), target);
    }
}
