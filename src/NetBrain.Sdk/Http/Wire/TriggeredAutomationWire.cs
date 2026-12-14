// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;
using Community.NetBrain.TriggeredAutomation;

namespace Community.NetBrain.Http.Wire;

/// <summary>A TAF call's body: the raw data, when the call takes it, and <c>option</c>, singular, as every example writes it (docs/upstream-defects.md, NB-API-076).</summary>
internal sealed record TafRequest(JsonElement? SpecificData, TafOption Option);

/// <summary>Get Trigger Diagnosis Definition's body.</summary>
internal sealed record TafDiagnosisRequest(int Type, TafOption Option);

internal sealed record TafOption
{
    public string? Scope { get; init; }

    public string? TenantId { get; init; }

    public string? DomainId { get; init; }

    public string? Source { get; init; }

    public string? Category { get; init; }

    public string? NbIncidentId { get; init; }

    public string? TaskId { get; init; }

    public string? TicketId { get; init; }

    public string? AccessCode { get; init; }

    public string? DiagnosisId { get; init; }

    public IReadOnlyList<TafParameter>? ManuallyParams { get; init; }

    public string? IncidentTypeName { get; init; }

    public IReadOnlyList<string>? ExcludeTaskIds { get; init; }

    public static TafOption For(NetBrainTafDomain? domain) => new() { Scope = domain?.Scope, TenantId = domain?.TenantId, DomainId = domain?.DomainId };
}

internal sealed record TafParameter(string Key, string Value);

internal sealed record PortalTicketRequest(string PortalId);

internal sealed record PermissionRequest(string? TenantId, string? DomainId, IReadOnlyList<string> Permissions);

internal sealed record IncidentReportRequest(IncidentTimeRange? TimeRange);

internal sealed record IncidentTimeRange(string? From, string? To);

internal sealed class TafIncidentEnvelope : NetBrainEnvelope
{
    public string? IncidentId { get; set; }

    public string? IncidentUrl { get; set; }

    public string? IncidentPortalUrl { get; set; }

    public string? TenantId { get; set; }

    public string? DomainId { get; set; }

    public string? TaskId { get; set; }

    public NetBrainTafIncident ToIncident() => new()
    {
        IncidentId = IncidentId,
        IncidentUrl = Url(IncidentUrl),
        IncidentPortalUrl = Url(IncidentPortalUrl),
        TenantId = TenantId,
        DomainId = DomainId,
        TaskId = TaskId,
        Extra = Rest,
    };

    private static Uri? Url(string? text) => !string.IsNullOrEmpty(text) && Uri.TryCreate(text, UriKind.RelativeOrAbsolute, out Uri? url) ? url : null;
}

internal sealed class TafResultEnvelope : NetBrainEnvelope
{
    public string? TenantId { get; set; }

    public string? DomainId { get; set; }

    public NetBrainTafTaskStatus? Status { get; set; }

    public string? StatusDesc { get; set; }

    [JsonPropertyName("NIResults")]
    public List<NetBrainTafIntentResult>? NIResults { get; set; }

    [JsonConverter(typeof(MomentConverter))]
    public DateTimeOffset? StartTime { get; set; }

    [JsonConverter(typeof(MomentConverter))]
    public DateTimeOffset? EndTime { get; set; }

    public bool? IsAITriggered { get; set; }

    public List<string>? CurrentTaskIds { get; set; }

    public NetBrainTafInsight? InsightMessage { get; set; }

    public NetBrainTafInsightMap? InsightMap { get; set; }

    public NetBrainTafResult ToResult(string taskId) => new()
    {
        TaskId = taskId,
        TenantId = TenantId,
        DomainId = DomainId,
        Status = Status,
        StatusText = StatusDesc,
        IntentResults = NIResults ?? [],
        StartTime = StartTime,
        EndTime = EndTime,
        IsAITriggered = IsAITriggered,
        CurrentTaskIds = CurrentTaskIds ?? [],
        Insight = InsightMessage,
        InsightMap = InsightMap,
        Extra = Rest,
    };
}

internal sealed class TafDiagnosesEnvelope : NetBrainEnvelope
{
    /// <summary>Spelled so in the table and every example.</summary>
    public List<NetBrainTafDiagnosis>? Diagnosises { get; set; }
}

internal sealed class PortalTicketEnvelope : NetBrainEnvelope
{
    public string? Ticket { get; set; }
}

internal sealed class PermissionEnvelope : NetBrainEnvelope
{
    public Dictionary<string, bool>? Privileges { get; set; }
}
