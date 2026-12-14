// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Collections;
using System.Management.Automation;
using System.Security;
using Community.NetBrain.TafLite;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Runs the Network Intent columns of an ADT view added to TAF Lite, by its endpoint and pass key (R12 and later; needs a PA licence).</para>
/// <para type="description">Every row and Network Intent column unless -FilterDevice, -RowFilter or -IntentColumn narrows them. Writes the task's id, for Get-NBTafLiteTask; with -Wait, follows the task and writes its intents with their result ids, for Get-NBIntentResult.</para>
/// </summary>
[Cmdlet(VerbsLifecycle.Start, "NBTafLiteTask", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(string), typeof(NetBrainTafLiteStatus))]
public sealed class StartNBTafLiteTaskCommand : NetBrainTafLiteCmdlet
{
    /// <summary><para type="description">The endpoint NetBrain made when the ADT view was added to TAF Lite, such as T100007.</para></summary>
    [Parameter(Mandatory = true, Position = 0)]
    public string Endpoint { get; set; } = string.Empty;

    /// <summary><para type="description">The key that opens the ADT view.</para></summary>
    [Parameter(Mandatory = true)]
    public SecureString PassKey { get; set; } = null!;

    /// <summary><para type="description">The devices whose rows to run, matched against the ADT's device column.</para></summary>
    [Parameter]
    public string[]? FilterDevice { get; set; }

    /// <summary><para type="description">The Network Intent columns to run, by display name.</para></summary>
    [Parameter]
    public string[]? IntentColumn { get; set; }

    /// <summary><para type="description">The rows to run, as a hashtable of column names and values, all of which a row must match.</para></summary>
    [Parameter]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Usage", "CA2227:Collection properties should be read only", Justification = "A cmdlet parameter is set by PowerShell.")]
    public IDictionary? RowFilter { get; set; }

    /// <summary><para type="description">Keeps the raw data.</para></summary>
    [Parameter]
    public SwitchParameter RawData { get; set; }

    /// <summary><para type="description">Live (NetBrain's default) or Baseline data.</para></summary>
    [Parameter]
    public NetBrainTafLiteDataSource? DataSource { get; set; }

    /// <summary><para type="description">How many Network Intent columns may run (NetBrain's default is 1).</para></summary>
    [Parameter]
    [ValidateRange(1, 1000)]
    public int? MaxIntentColumns { get; set; }

    /// <summary><para type="description">Waits for the task to finish and writes its intents.</para></summary>
    [Parameter]
    public SwitchParameter Wait { get; set; }

    /// <summary><para type="description">How long to pause between state checks while waiting, such as 30s; a bare number is seconds. 5 seconds when left out.</para></summary>
    [Parameter]
    [Alias("PollIntervalSec")]
    [NetBrainDurationTransformation]
    [NetBrainDurationRange(1, 3600)]
    public TimeSpan PollInterval { get; set; } = TimeSpan.FromSeconds(5);

    /// <summary><para type="description">How long to wait in all, such as 30m; a bare number is seconds. 30 minutes when left out.</para></summary>
    [Parameter]
    [Alias("TimeoutSec")]
    [NetBrainDurationTransformation]
    [NetBrainDurationRange(1, 86400)]
    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(1800);

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (Lite("Start-NBTafLiteTask") is not { } lite || !ShouldProcess(Endpoint, "Run the ADT view's Network Intents")) return;
        NetBrainTafLiteRunRequest run = new()
        {
            Endpoint = Endpoint,
            PassKey = Plain(PassKey),
            FilterDevices = FilterDevice ?? [],
            IntentColumns = IntentColumn ?? [],
            RowFilter = Pairs(RowFilter),
            RawData = RawData.IsPresent ? true : null,
            DataSource = DataSource,
            MaxIntentColumns = MaxIntentColumns,
        };
        if (Wait)
        {
            TimeSpan poll = PollInterval, timeout = Timeout;
            _ = TryWrite(ct => lite.RunAndWaitAsync(run, poll, timeout, ct), Endpoint);
        }
        else
        {
            _ = TryWrite(ct => lite.StartAsync(run, ct), Endpoint);
        }
    }
}
