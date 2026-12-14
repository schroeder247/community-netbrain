// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.TriggeredAutomation;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets the API Triggered Task Report: the incidents API triggers made (R11.1 and later).</para>
/// <para type="description">Every incident unless -Start or -End narrows them. Times without a zone are local.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBIncidentReport")]
[OutputType(typeof(NetBrainIncident))]
public sealed class GetNBIncidentReportCommand : NetBrainTafCmdlet
{
    /// <summary><para type="description">The earliest time.</para></summary>
    [Parameter]
    public DateTime? Start { get; set; }

    /// <summary><para type="description">The latest time.</para></summary>
    [Parameter]
    public DateTime? End { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (Taf("Get-NBIncidentReport") is not { } taf) return;
        DateTimeOffset? earliest = Moment(Start), latest = Moment(End);
        _ = TryWriteEach(ct => taf.GetIncidentReportAsync(earliest, latest, ct));
    }

    private static DateTimeOffset? Moment(DateTime? time) =>
        time is not { } t ? null : t.Kind == DateTimeKind.Unspecified ? new DateTimeOffset(DateTime.SpecifyKind(t, DateTimeKind.Local)) : new DateTimeOffset(t);
}
