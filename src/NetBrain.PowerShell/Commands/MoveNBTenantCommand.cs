// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Moves tenants, with their Front Servers, to another Front Server Controller or group (R12 and later).</para>
/// <para type="description">-Name moves those tenants; -SourceController moves every tenant of that controller or group. NetBrain's success: false is written as an error.</para>
/// </summary>
[Cmdlet(VerbsCommon.Move, "NBTenant", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.High, DefaultParameterSetName = "ByName")]
[OutputType(typeof(void))]
public sealed class MoveNBTenantCommand : NetBrainR12Cmdlet
{
    /// <summary><para type="description">The tenants' names.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ParameterSetName = "ByName", ValueFromPipelineByPropertyName = true)]
    [Alias("TenantName")]
    [ArgumentCompleter(typeof(NetBrainTenantCompleter))]
    public string[] Name { get; set; } = [];

    /// <summary><para type="description">The controller or group whose every tenant to move.</para></summary>
    [Parameter(Mandatory = true, ParameterSetName = "ByController")]
    public string SourceController { get; set; } = string.Empty;

    /// <summary><para type="description">The controller or group to move them to.</para></summary>
    [Parameter(Mandatory = true)]
    public string TargetController { get; set; } = string.Empty;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (R12("Move-NBTenant") is not { } r12) return;
        string target = TargetController;
        if (ParameterSetName == "ByController")
        {
            string source = SourceController;
            if (!ShouldProcess(source, "Move every tenant to " + target)) return;
            _ = TryRun(async ct => Check(await r12.DataCenter.TransferTenantsAsync(source, target, ct).ConfigureAwait(false), "move the tenants", source), source);
            return;
        }
        string[] names = Name;
        if (!ShouldProcess(string.Join(", ", names), "Move to " + target)) return;
        _ = TryRun(async ct => Check(await r12.DataCenter.MigrateTenantsAsync(names, target, ct).ConfigureAwait(false), "move the tenants", target), target);
    }
}
