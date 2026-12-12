// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.DataCenter;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets the state of the data center the connected web API server belongs to: Active, Inactive, Activating, Deactivating (R12.3 and later).</para>
/// <para type="description">Connect to each data center's own web API server to read its state.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBDataCenterStatus")]
[OutputType(typeof(NetBrainDataCenterStatus))]
public sealed class GetNBDataCenterStatusCommand : NetBrainR12Cmdlet
{
    /// <summary><para type="description">Seconds NetBrain may take to tell (NetBrain's default is 30).</para></summary>
    [Parameter]
    [ValidateRange(1, 3600)]
    public int? TimeoutSec { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (R12("Get-NBDataCenterStatus") is not { } r12) return;
        TimeSpan? timeout = TimeoutSec is { } s ? TimeSpan.FromSeconds(s) : null;
        _ = TryRun(async ct =>
        {
            NetBrainDataCenterStatus? status = await r12.DataCenter.GetStatusAsync(timeout, ct).ConfigureAwait(false);
            if (status is { } known) NetBrainPipeline.Current?.Post(cmdlet => cmdlet.WriteObject(known));
            else NetBrainPipeline.Current?.Post(cmdlet => cmdlet.WriteWarning("NetBrain answered a data center state its page does not list."));
        });
    }
}
