// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using System.Text.Json;
using Community.NetBrain.TriggeredAutomation;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Posts a third-party event's message to an existing NetBrain incident (TAF, R10.1 and later).</para>
/// <para type="description">-Data is the event's raw data: a hashtable, an object or JSON text. Names the incident by -IncidentId or by the -TaskId a trigger wrote (a trigger's incident through the pipeline carries both).</para>
/// </summary>
[Cmdlet(VerbsData.Update, "NBIncident", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(void))]
public sealed class UpdateNBIncidentCommand : NetBrainTafCmdlet
{
    /// <summary><para type="description">The event's raw data: a hashtable, an object or JSON text.</para></summary>
    [Parameter(Mandatory = true, Position = 0)]
    public object Data { get; set; } = null!;

    /// <summary><para type="description">The source address of an IT System Mapping in System Management.</para></summary>
    [Parameter(Mandatory = true)]
    public string Source { get; set; } = string.Empty;

    /// <summary><para type="description">The category of that IT System Mapping.</para></summary>
    [Parameter]
    public string? Category { get; set; }

    /// <summary><para type="description">The incident's id.</para></summary>
    [Parameter(ValueFromPipelineByPropertyName = true)]
    public string? IncidentId { get; set; }

    /// <summary><para type="description">The task id a trigger wrote.</para></summary>
    [Parameter(ValueFromPipelineByPropertyName = true)]
    public string? TaskId { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (IncidentId is null && TaskId is null)
        {
            WriteError(new ErrorRecord(new PSArgumentException("Give -IncidentId or -TaskId."), "NoIncident", ErrorCategory.InvalidArgument, null));
            return;
        }
        if (Taf("Update-NBIncident") is not { } taf || !TryData(Data, out JsonElement data)) return;
        string target = IncidentId ?? TaskId!;
        if (!ShouldProcess(target, "Post a message to the incident")) return;
        NetBrainTafRequest request = new() { SpecificData = data, Domain = Domain, Source = Source, Category = Category, IncidentId = IncidentId, TaskId = TaskId };
        _ = TryRun(ct => taf.UpdateIncidentAsync(request, ct), target);
    }
}
