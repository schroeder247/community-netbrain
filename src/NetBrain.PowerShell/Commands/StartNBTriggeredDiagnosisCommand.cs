// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Collections;
using System.Management.Automation;
using System.Text.Json;
using Community.NetBrain.TriggeredAutomation;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Triggers a NetBrain diagnosis from a third-party event (TAF, R10.1 and later): by incident type, a Triggered Diagnosis named by hand, or an incident type's diagnosis run directly.</para>
/// <para type="description">-Data is the event's raw data: a hashtable, an object or JSON text. With neither -DiagnosisId nor -IncidentTypeName, NetBrain matches the event to an incident type (Auto Trigger); NetBrain answers success even when nothing matches. -DiagnosisId triggers that definition by hand with -Parameter (Get-NBTriggeredDiagnosisDefinition lists them) and needs -Source. -IncidentTypeName runs that type's diagnosis directly. Writes the incident and task; with -Wait, follows the task and writes its results.</para>
/// </summary>
[Cmdlet(VerbsLifecycle.Start, "NBTriggeredDiagnosis", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(NetBrainTafIncident), typeof(NetBrainTafResult))]
public sealed class StartNBTriggeredDiagnosisCommand : NetBrainTafCmdlet
{
    /// <summary><para type="description">The event's raw data: a hashtable, an object or JSON text.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipeline = true)]
    public object Data { get; set; } = null!;

    /// <summary><para type="description">The source address of an IT System Mapping in System Management; needed with -DiagnosisId.</para></summary>
    [Parameter]
    public string? Source { get; set; }

    /// <summary><para type="description">The category of that IT System Mapping.</para></summary>
    [Parameter]
    public string? Category { get; set; }

    /// <summary><para type="description">An existing NetBrain incident to add to.</para></summary>
    [Parameter]
    public string? IncidentId { get; set; }

    /// <summary><para type="description">The task id an earlier trigger wrote, whose incident type to use again.</para></summary>
    [Parameter]
    public string? TaskId { get; set; }

    /// <summary><para type="description">The third-party ticket's id, recorded with the raw data.</para></summary>
    [Parameter]
    public string? TicketId { get; set; }

    /// <summary><para type="description">The access code a new incident gets (R11.1b and later); NetBrain makes one up when left out.</para></summary>
    [Parameter]
    public string? AccessCode { get; set; }

    /// <summary><para type="description">A Triggered Diagnosis definition to trigger by hand.</para></summary>
    [Parameter]
    public string? DiagnosisId { get; set; }

    /// <summary><para type="description">The definition's parameters, as a hashtable of names and values, with -DiagnosisId.</para></summary>
    [Parameter]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Usage", "CA2227:Collection properties should be read only", Justification = "A cmdlet parameter is set by PowerShell.")]
    public IDictionary? Parameter { get; set; }

    /// <summary><para type="description">An incident type whose diagnosis to run directly, skipping the lookup.</para></summary>
    [Parameter]
    public string? IncidentTypeName { get; set; }

    /// <summary><para type="description">Waits for the task to stop running and writes its results.</para></summary>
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
        if (DiagnosisId is not null && IncidentTypeName is not null)
        {
            ThrowTerminatingError(new ErrorRecord(new PSArgumentException("Give -DiagnosisId or -IncidentTypeName, not both."), "DiagnosisAndIncidentType", ErrorCategory.InvalidArgument, null));
        }
        if (Taf("Start-NBTriggeredDiagnosis") is not { } taf || !TryData(Data, out JsonElement data)) return;
        NetBrainTafRequest request = new()
        {
            SpecificData = data,
            Domain = Domain,
            Source = Source,
            Category = Category,
            IncidentId = IncidentId,
            TaskId = TaskId,
            TicketId = TicketId,
            AccessCode = AccessCode,
        };
        string what = DiagnosisId is { } id ? "Trigger diagnosis " + id : IncidentTypeName is { } type ? "Run incident type " + type : "Trigger by incident type";
        if (!ShouldProcess("NetBrain", what)) return;
        string? diagnosisId = DiagnosisId, incidentType = IncidentTypeName;
        Dictionary<string, string>? parameters = Pairs(Parameter);
        NetBrainTafDomain? domain = Domain;
        bool wait = Wait;
        TimeSpan poll = PollInterval, timeout = Timeout;
        _ = TryRun(async ct =>
        {
            NetBrainTafIncident incident = diagnosisId is not null ? await taf.TriggerManuallyAsync(request, diagnosisId, parameters, ct).ConfigureAwait(false)
                : incidentType is not null ? await taf.RunDiagnosisAsync(request, incidentType, ct).ConfigureAwait(false)
                : await taf.TriggerAsync(request, ct).ConfigureAwait(false);
            if (!wait || incident.TaskId is null)
            {
                NetBrainPipeline.Current?.Post(cmdlet => cmdlet.WriteObject(incident));
                return;
            }
            NetBrainTafResult result = await taf.WaitAsync(incident.TaskId, domain, poll, timeout, ct).ConfigureAwait(false);
            NetBrainPipeline.Current?.Post(cmdlet => cmdlet.WriteObject(result));
        });
    }
}
