// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Removes seed addresses from a discovery task.</para>
/// <para type="description">With no -ManagementIp, removes every seed; asks for confirmation then.</para>
/// </summary>
[Cmdlet(VerbsCommon.Remove, "NBDiscoverySeed", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(void))]
public sealed class RemoveNBDiscoverySeedCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The task, by name or id.</para></summary>
    [Parameter(Mandatory = true, Position = 0)]
    [Alias("Name", "Id")]
    public string Task { get; set; } = string.Empty;

    /// <summary><para type="description">The addresses to remove; every seed when left out.</para></summary>
    [Parameter(Position = 1, ValueFromPipelineByPropertyName = true)]
    [Alias("Ip", "MgmtIp")]
    public string[]? ManagementIp { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        bool all = ManagementIp is not { Length: > 0 };
        if (all ? !ShouldContinue("Remove every seed of " + Task + "?", "Remove-NBDiscoverySeed") : !ShouldProcess(Task, "Remove seeds " + string.Join(", ", ManagementIp!))) return;
        _ = TryRun(ct => Service.Discovery.RemoveSeedsAsync(Task, ManagementIp, ct), Task);
    }
}
