// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Activates or deactivates the data center the connected web API server belongs to (R12 and later).</para>
/// <para type="description">To fail over, deactivate the active data center through its own web API server, then activate the backup through the backup's. NetBrain's success: false is written as an error.</para>
/// </summary>
[Cmdlet(VerbsCommon.Set, "NBDataCenterStatus", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.High)]
[OutputType(typeof(void))]
public sealed class SetNBDataCenterStatusCommand : NetBrainR12Cmdlet
{
    /// <summary><para type="description">Active or Inactive.</para></summary>
    [Parameter(Mandatory = true, Position = 0)]
    [ValidateSet("Active", "Inactive")]
    public string State { get; set; } = string.Empty;

    /// <summary><para type="description">Seconds the switch may take.</para></summary>
    [Parameter]
    [ValidateRange(1, 86400)]
    public int TimeoutSec { get; set; } = 30;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (R12("Set-NBDataCenterStatus") is not { } r12) return;
        bool activate = string.Equals(State, "Active", StringComparison.OrdinalIgnoreCase);
        string what = activate ? "activate the data center" : "deactivate the data center";
        if (!ShouldProcess(Server.Name, what)) return;
        TimeSpan timeout = TimeSpan.FromSeconds(TimeoutSec);
        _ = TryRun(async ct => Check(await r12.DataCenter.SwitchAsync(activate, timeout, ct).ConfigureAwait(false), what, null));
    }
}
