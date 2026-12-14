// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Stops a running path calculation.</para>
/// <para type="description">Pipe the task id from Start-NBPathCalculation. Warns when NetBrain answers that it did not stop it.</para>
/// </summary>
[Cmdlet(VerbsLifecycle.Stop, "NBPathCalculation", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(void))]
public sealed class StopNBPathCalculationCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The calculation's task id.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true)]
    public string TaskId { get; set; } = string.Empty;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (!ShouldProcess(TaskId, "Stop path calculation")) return;
        _ = TryRun(async ct =>
        {
            if (!await Service.Paths.StopAsync(TaskId, ct).ConfigureAwait(false))
                NetBrainPipeline.Current?.Post(cmdlet => cmdlet.WriteWarning("NetBrain did not stop path calculation " + TaskId + "."));
        }, TaskId);
    }
}
