// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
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
    /// <summary><para type="description">How long NetBrain may take to tell: 45s, 2m, or a number of seconds, sent in whole seconds (NetBrain's default is 30 seconds).</para></summary>
    [Parameter]
    [Alias("TimeoutSec")]
    [NetBrainDurationTransformation]
    [NetBrainDurationRange(1, 3600)]
    public TimeSpan? Timeout { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (R12("Get-NBDataCenterStatus") is not { } r12) return;
        TimeSpan? timeout = Timeout;
        _ = TryRun(async ct =>
        {
            NetBrainDataCenterStatus status = await r12.DataCenter.GetStatusAsync(timeout, ct).ConfigureAwait(false);
            if (!Enum.IsDefined(status)) NetBrainPipeline.Current?.Post(cmdlet => cmdlet.WriteWarning("NetBrain answered a data center state its page does not list: " + status + "."));
            NetBrainPipeline.Current?.Post(cmdlet => cmdlet.WriteObject(status));
        });
    }
}
