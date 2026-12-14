// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.DeviceTuning;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets how tuning each device went: ping, Telnet/SSH, login, enable, what it found, and the log.</para>
/// <para type="description">Names the task by the id Start-NBDeviceTune wrote, or takes it through the pipeline; -Hostname narrows to some devices. Warns when the task has not stopped, as its results are then partial.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBDeviceTuneResult")]
[OutputType(typeof(NetBrainTuneDeviceResult))]
public sealed class GetNBDeviceTuneResultCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The tune task's id.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true)]
    public string TaskId { get; set; } = string.Empty;

    /// <summary><para type="description">Only these devices' results.</para></summary>
    [Parameter]
    public string[]? Hostname { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        string taskId = TaskId;
        string[]? hostnames = Hostname;
        NetBrainDeviceTuningClient tuning = Service.DeviceTuning;
        _ = TryWriteEach(async ct =>
        {
            NetBrainTuneResult result = await tuning.GetResultAsync(taskId, hostnames, ct).ConfigureAwait(false);
            if (result.Status != NetBrainTuneTaskStatus.Stopped)
                NetBrainPipeline.Current?.Post(cmdlet => cmdlet.WriteWarning("Tune task " + taskId + " is " + result.Status + "; its results are partial."));
            return result.Devices;
        }, target: taskId);
    }
}
