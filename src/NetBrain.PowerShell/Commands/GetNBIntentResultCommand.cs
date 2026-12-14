// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.TafLite;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets a Network Intent's results: its status codes, CSV tables, the commands' raw data and its maps (R12 and later).</para>
/// <para type="description">With -Endpoint and -ResultId, a result of a TAF Lite task (pipe the Intents of Get-NBTafLiteTask); with -Intent, the intent's latest results, whatever ran it, from -Start to -End. -Output narrows the parts. A result may carry only a DownloadTicketId: pipe it to Save-NBDownload.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBIntentResult", DefaultParameterSetName = "Task")]
[OutputType(typeof(NetBrainIntentResult))]
public sealed class GetNBIntentResultCommand : NetBrainTafLiteCmdlet
{
    /// <summary><para type="description">The ADT view's endpoint.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ParameterSetName = "Task")]
    public string Endpoint { get; set; } = string.Empty;

    /// <summary><para type="description">The intent result's id.</para></summary>
    [Parameter(Mandatory = true, Position = 1, ParameterSetName = "Task", ValueFromPipelineByPropertyName = true)]
    public string ResultId { get; set; } = string.Empty;

    /// <summary><para type="description">The Network Intent's id or path, such as Public\ni1.</para></summary>
    [Parameter(Mandatory = true, ParameterSetName = "Latest")]
    public string Intent { get; set; } = string.Empty;

    /// <summary><para type="description">The earliest run time.</para></summary>
    [Parameter(ParameterSetName = "Latest")]
    public DateTime? Start { get; set; }

    /// <summary><para type="description">The latest run time.</para></summary>
    [Parameter(ParameterSetName = "Latest")]
    public DateTime? End { get; set; }

    /// <summary><para type="description">The parts: All (the default), RawData, StatusCodes, Csv, Maps.</para></summary>
    [Parameter]
    public NetBrainIntentOutput[]? Output { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (Lite("Get-NBIntentResult") is not { } lite) return;
        NetBrainIntentOutput[]? outputs = Output;
        if (ParameterSetName == "Latest")
        {
            string intent = Intent;
            DateTimeOffset? earliest = Moment(Start), latest = Moment(End);
            _ = TryWriteEach(ct => lite.GetLatestIntentResultsAsync(intent, earliest, latest, outputs, ct), target: intent);
        }
        else
        {
            string endpoint = Endpoint, resultId = ResultId;
            _ = TryWriteEach(ct => lite.GetIntentResultsAsync(endpoint, resultId, outputs, ct), target: resultId);
        }
    }

    private static DateTimeOffset? Moment(DateTime? time) =>
        time is not { } t ? null : t.Kind == DateTimeKind.Unspecified ? new DateTimeOffset(DateTime.SpecifyKind(t, DateTimeKind.Local)) : new DateTimeOffset(t);
}
