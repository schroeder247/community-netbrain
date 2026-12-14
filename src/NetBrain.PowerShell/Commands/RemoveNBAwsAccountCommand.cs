// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Deletes an AWS account from API Server Manager (R10.0a and later).</para>
/// <para type="description">Remove-NBTechInstance deletes the data NetBrain discovered through it.</para>
/// </summary>
[Cmdlet(VerbsCommon.Remove, "NBAwsAccount", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.High)]
[OutputType(typeof(void))]
public sealed class RemoveNBAwsAccountCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The API server's id.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true)]
    public string Id { get; set; } = string.Empty;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        string id = Id;
        if (!ShouldProcess(id, "Delete the AWS account")) return;
        _ = TryRun(ct => Service.ApiServers.DeleteAwsAccountAsync(id, ct), id);
    }
}
