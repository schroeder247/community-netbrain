// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Benchmark;
using Community.NetBrain.Discovery;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Changes a benchmark task.</para>
/// <para type="description">Changes only what is given and NetBrain keeps the rest (R10.1 and later; 8.x needs -StartDate, -Schedule and a scope on every change). -AllDevices sets the scope back to every device. -RetrieveData and -PluginStage need R13 and replace the task's whole selection.</para>
/// </summary>
[Cmdlet(VerbsCommon.Set, "NBBenchmarkTask", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(void))]
public sealed class SetNBBenchmarkTaskCommand : NetBrainBenchmarkTaskCmdlet
{
    /// <summary><para type="description">When it runs, in the server's time zone.</para></summary>
    [Parameter]
    public NetBrainDiscoverySchedule? Schedule { get; set; }

    /// <summary><para type="description">A new name.</para></summary>
    [Parameter]
    public string? NewName { get; set; }

    /// <summary><para type="description">Covers every device of the domain.</para></summary>
    [Parameter]
    public SwitchParameter AllDevices { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (!ShouldProcess(Name, "Change benchmark task")) return;
        NetBrainBenchmarkTaskDefinition task = Definition(Schedule);
        _ = TryRun(ct => Service.Benchmark.UpdateAsync(task, NewName, ct), Name);
    }

    /// <inheritdoc/>
    private protected override NetBrainBenchmarkScope? Scope()
    {
        if (!AllDevices) return base.Scope();
        if (DeviceGroup is { Length: > 0 } || Site is { Length: > 0 }) throw new PSArgumentException("-AllDevices covers every device; leave out -DeviceGroup and -Site.");
        return NetBrainBenchmarkScope.AllDevices;
    }
}
