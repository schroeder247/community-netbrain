// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.DeviceTuning;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Tunes devices' access: has NetBrain try reaching them by ping, SNMP, CLI login and enable mode with its network settings.</para>
/// <para type="description">Names the devices, or takes them from Get-NBDevice through the pipeline (together, in one task); every device when none is named. -Check narrows the checks (all four when left out, as NetBrain's example asks). Writes the task's id, for Get-NBDeviceTuneResult; with -Wait, follows the task and writes each device's result.</para>
/// </summary>
[Cmdlet(VerbsLifecycle.Start, "NBDeviceTune", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(string), typeof(NetBrainTuneDeviceResult))]
public sealed class StartNBDeviceTuneCommand : NetBrainServerCmdlet
{
    private readonly List<string> _hostnames = [];

    /// <summary><para type="description">The devices; every device when left out and nothing is piped.</para></summary>
    [Parameter(Position = 0, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true)]
    public string[]? Hostname { get; set; }

    /// <summary><para type="description">The checks: Ping, Snmp, CliLogin and CliEnable; all four when left out.</para></summary>
    [Parameter]
    [ValidateSet("Ping", "Snmp", "CliLogin", "CliEnable")]
    public string[]? Check { get; set; }

    /// <summary><para type="description">Waits for the task to stop and writes each device's result.</para></summary>
    [Parameter]
    public SwitchParameter Wait { get; set; }

    /// <summary><para type="description">How long to pause between state checks while waiting, such as 30s; a bare number is seconds. 5 seconds when left out.</para></summary>
    [Parameter]
    [Alias("PollIntervalSec")]
    [NetBrainDurationTransformation]
    [NetBrainDurationRange(1, 3600)]
    public TimeSpan PollInterval { get; set; } = TimeSpan.FromSeconds(5);

    /// <summary><para type="description">How long to wait in all, such as 30m; a bare number is seconds. 1 hour when left out.</para></summary>
    [Parameter]
    [Alias("TimeoutSec")]
    [NetBrainDurationTransformation]
    [NetBrainDurationRange(1, 86400)]
    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(3600);

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (Hostname is { } names) _hostnames.AddRange(names);
    }

    /// <inheritdoc/>
    protected override void EndProcessing()
    {
        // Devices piped from a search that found none are no devices, not every device.
        if (MyInvocation.ExpectingInput && _hostnames.Count == 0)
        {
            WriteVerbose("No device came through the pipeline: nothing to tune.");
            base.EndProcessing();
            return;
        }
        string target = _hostnames.Count == 0 ? "every device" : string.Join(", ", _hostnames);
        if (ShouldProcess(target, "Tune device access"))
        {
            bool Checks(string name) => Check is null || Check.Contains(name, StringComparer.OrdinalIgnoreCase);
            NetBrainTuneRequest request = new()
            {
                Hostnames = _hostnames.Count == 0 ? null : [.. _hostnames],
                CheckPing = Checks("Ping"),
                CheckSnmp = Checks("Snmp"),
                CheckCliLogin = Checks("CliLogin"),
                CheckCliEnable = Checks("CliEnable"),
            };
            NetBrainDeviceTuningClient tuning = Service.DeviceTuning;
            if (Wait)
            {
                TimeSpan poll = PollInterval, timeout = Timeout;
                _ = TryWriteEach(async ct => (await tuning.RunAndWaitAsync(request, poll, timeout, ct).ConfigureAwait(false)).Devices, target: target);
            }
            else
            {
                _ = TryWrite(ct => tuning.StartAsync(request, ct), target);
            }
        }
        base.EndProcessing();
    }
}
