// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Deletes the data NetBrain discovered from a cloud or controller instance, such as an AWS account (R10 and later).</para>
/// <para type="description">-TechType names the technology, such as AWS or Azure; -Instance the instance: an AWS account id, an Azure client id, an APIC or vCenter address.</para>
/// </summary>
[Cmdlet(VerbsCommon.Remove, "NBTechInstance", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.High)]
[OutputType(typeof(void))]
public sealed class RemoveNBTechInstanceCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The technology, such as AWS or Azure.</para></summary>
    [Parameter(Mandatory = true, Position = 0)]
    public string TechType { get; set; } = string.Empty;

    /// <summary><para type="description">The instance.</para></summary>
    [Parameter(Mandatory = true, Position = 1, ValueFromPipelineByPropertyName = true)]
    [Alias("AccountId")]
    public string Instance { get; set; } = string.Empty;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        string type = TechType, instance = Instance;
        if (!ShouldProcess(type + " " + instance, "Delete the instance's discovered data")) return;
        _ = TryRun(ct => Service.ApiServers.DeleteTechInstanceAsync(type, instance, ct), instance);
    }
}
