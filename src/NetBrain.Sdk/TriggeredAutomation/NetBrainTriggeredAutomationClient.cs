// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Globalization;
using System.Text.Json;
using Community.NetBrain.Http;
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.TriggeredAutomation;

/// <summary>
/// Runs NetBrain's Triggered Automation Framework (TAF, R10.1 and later): triggers diagnoses from third-party events,
/// automatically by incident type or by hand, reads their results, posts messages to their incidents, and reads the API
/// Triggered Task Report (R11.1 and later). The R11, R12 and R13 families take the same calls.
/// </summary>
public class NetBrainTriggeredAutomationClient
{
    private const string Taf = "/V1/TAF/";

    private readonly NetBrainTransport? _transport;

    /// <summary>Initializes a client for a mock, which overrides the members it uses.</summary>
    protected NetBrainTriggeredAutomationClient()
    {
    }

    internal NetBrainTriggeredAutomationClient(NetBrainTransport transport) => _transport = transport;

    private protected NetBrainTransport Transport =>
        _transport ?? throw new InvalidOperationException("This client was made for a mock; override the members the test uses.");

    /// <summary>Creates an Integrated IT System data model, or merges it into the one of that name (<c>POST /V1/TAF/AutoMapping</c>).</summary>
    /// <param name="model">The data model.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes when NetBrain has it.</returns>
    public virtual Task SetDataModelAsync(NetBrainItSystemModel model, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(model);
        ArgumentException.ThrowIfNullOrWhiteSpace(model.Name, nameof(model));
        ArgumentException.ThrowIfNullOrWhiteSpace(model.Source, nameof(model));
        return Transport.SendAsync(NetBrainRequest.Post(Taf + "AutoMapping").Body(model, TriggeredAutomationJsonContext.Default.NetBrainItSystemModel), cancellationToken);
    }

    /// <summary>
    /// Triggers a diagnosis from a third-party event (Auto Trigger, <c>POST /V1/TAF/Auto</c>): NetBrain matches it to an
    /// incident type and runs that type's diagnosis.
    /// </summary>
    /// <param name="request">The event and how to match it.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The incident and task; follow the task with <see cref="GetResultAsync"/> or <see cref="WaitAsync"/>.</returns>
    /// <remarks>
    /// NetBrain answers success even when no incident type matches and no task runs; Domain Mapping, IT System Mapping, an
    /// incident type and its diagnosis must be set up first.
    /// </remarks>
    public virtual Task<NetBrainTafIncident> TriggerAsync(NetBrainTafRequest request, CancellationToken cancellationToken = default)
    {
        TafOption option = Option(request) with
        {
            Source = request.Source,
            Category = request.Category,
            NbIncidentId = request.IncidentId,
            TaskId = request.TaskId,
            TicketId = request.TicketId,
            AccessCode = request.AccessCode,
        };
        return IncidentAsync("Auto", new TafRequest(request.SpecificData, option), cancellationToken);
    }

    /// <summary>Lists the Triggered Diagnosis definitions that can be triggered by hand (<c>POST /V1/TAF/ManuallyDiagnosis</c>).</summary>
    /// <param name="kind">Definitions that trigger a map, or a diagnosis task.</param>
    /// <param name="domain">Where to look; NetBrain's only domain when <see langword="null"/>.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The definitions, with the parameters each takes.</returns>
    public virtual Task<IReadOnlyList<NetBrainTafDiagnosis>> GetDiagnosesAsync(NetBrainTafManualKind kind, NetBrainTafDomain? domain = null, CancellationToken cancellationToken = default)
    {
        if (kind is not (NetBrainTafManualKind.Map or NetBrainTafManualKind.Diagnosis)) throw new ArgumentOutOfRangeException(nameof(kind), kind, "Map or Diagnosis.");
        return Transport.SendAsync(NetBrainRequest.Post(Taf + "ManuallyDiagnosis").Body(new TafDiagnosisRequest((int)kind, TafOption.For(domain)), TriggeredAutomationJsonContext.Default.TafDiagnosisRequest),
            TriggeredAutomationJsonContext.Default.TafDiagnosesEnvelope, static reply => (IReadOnlyList<NetBrainTafDiagnosis>)(reply.Diagnosises ?? []), cancellationToken);
    }

    /// <summary>Triggers a Triggered Diagnosis definition by hand (Manually Trigger, <c>POST /V1/TAF/Manually</c>).</summary>
    /// <param name="request">The event; its source is required.</param>
    /// <param name="diagnosisId">The definition's id, from <see cref="GetDiagnosesAsync"/>.</param>
    /// <param name="parameters">The definition's parameters, by name; none when <see langword="null"/>.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The incident and task.</returns>
    public virtual Task<NetBrainTafIncident> TriggerManuallyAsync(NetBrainTafRequest request, string diagnosisId, IReadOnlyDictionary<string, string>? parameters = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(diagnosisId);
        TafOption option = Option(request) with
        {
            Source = Required(request.Source, "A manual trigger needs the request's Source."),
            Category = request.Category,
            NbIncidentId = request.IncidentId,
            TaskId = request.TaskId,
            TicketId = request.TicketId,
            AccessCode = request.AccessCode,
            DiagnosisId = diagnosisId,
            ManuallyParams = parameters is null ? null : [.. parameters.Select(p => new TafParameter(p.Key, p.Value))],
        };
        return IncidentAsync("Manually", new TafRequest(request.SpecificData, option), cancellationToken);
    }

    /// <summary>Runs an incident type's diagnosis directly, skipping the incident type lookup (Run Diagnosis, <c>POST /V1/TAF/Run</c>).</summary>
    /// <param name="request">The event; an incident to add to is optional, its source and category are not sent.</param>
    /// <param name="incidentTypeName">The incident type.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The incident and task.</returns>
    public virtual Task<NetBrainTafIncident> RunDiagnosisAsync(NetBrainTafRequest request, string incidentTypeName, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(incidentTypeName);
        TafOption option = Option(request) with { IncidentTypeName = incidentTypeName, NbIncidentId = request.IncidentId };
        return IncidentAsync("Run", new TafRequest(request.SpecificData, option), cancellationToken);
    }

    /// <summary>Triggers by incident type (<see cref="TriggerAsync"/>), and waits for the task it starts (<see cref="WaitAsync"/>).</summary>
    /// <param name="request">The event and how to match it; its domain is where the task is followed.</param>
    /// <param name="pollInterval">How often to ask; 5 seconds when <see langword="null"/>.</param>
    /// <param name="timeout">How long to wait in all; 30 minutes when <see langword="null"/>.</param>
    /// <param name="cancellationToken">Cancels the call or the wait (a started task goes on on the server).</param>
    /// <returns>The results once the task is finished, failed or aborted.</returns>
    /// <exception cref="NetBrainApiException">NetBrain started no task (no incident type matched the event).</exception>
    /// <exception cref="TimeoutException">The task was still pending or running after <paramref name="timeout"/>.</exception>
    public virtual async Task<NetBrainTafResult> TriggerAndWaitAsync(NetBrainTafRequest request, TimeSpan? pollInterval = null, TimeSpan? timeout = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        NetBrainTafIncident incident = await TriggerAsync(request, cancellationToken).ConfigureAwait(false);
        return await FollowAsync(request.Domain, incident, pollInterval, timeout, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Triggers a Triggered Diagnosis definition by hand (<see cref="TriggerManuallyAsync"/>), and waits for the task it starts (<see cref="WaitAsync"/>).</summary>
    /// <param name="request">The event; its source is required, and its domain is where the task is followed.</param>
    /// <param name="diagnosisId">The definition's id, from <see cref="GetDiagnosesAsync"/>.</param>
    /// <param name="parameters">The definition's parameters, by name; none when <see langword="null"/>.</param>
    /// <param name="pollInterval">How often to ask; 5 seconds when <see langword="null"/>.</param>
    /// <param name="timeout">How long to wait in all; 30 minutes when <see langword="null"/>.</param>
    /// <param name="cancellationToken">Cancels the call or the wait (a started task goes on on the server).</param>
    /// <returns>The results once the task is finished, failed or aborted.</returns>
    /// <exception cref="NetBrainApiException">NetBrain started no task.</exception>
    /// <exception cref="TimeoutException">The task was still pending or running after <paramref name="timeout"/>.</exception>
    public virtual async Task<NetBrainTafResult> TriggerManuallyAndWaitAsync(NetBrainTafRequest request, string diagnosisId, IReadOnlyDictionary<string, string>? parameters = null,
        TimeSpan? pollInterval = null, TimeSpan? timeout = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        NetBrainTafIncident incident = await TriggerManuallyAsync(request, diagnosisId, parameters, cancellationToken).ConfigureAwait(false);
        return await FollowAsync(request.Domain, incident, pollInterval, timeout, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Runs an incident type's diagnosis directly (<see cref="RunDiagnosisAsync"/>), and waits for its task (<see cref="WaitAsync"/>).</summary>
    /// <param name="request">The event; its domain is where the task is followed.</param>
    /// <param name="incidentTypeName">The incident type.</param>
    /// <param name="pollInterval">How often to ask; 5 seconds when <see langword="null"/>.</param>
    /// <param name="timeout">How long to wait in all; 30 minutes when <see langword="null"/>.</param>
    /// <param name="cancellationToken">Cancels the call or the wait (a started task goes on on the server).</param>
    /// <returns>The results once the task is finished, failed or aborted.</returns>
    /// <exception cref="NetBrainApiException">NetBrain started no task.</exception>
    /// <exception cref="TimeoutException">The task was still pending or running after <paramref name="timeout"/>.</exception>
    public virtual async Task<NetBrainTafResult> RunDiagnosisAndWaitAsync(NetBrainTafRequest request, string incidentTypeName, TimeSpan? pollInterval = null, TimeSpan? timeout = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        NetBrainTafIncident incident = await RunDiagnosisAsync(request, incidentTypeName, cancellationToken).ConfigureAwait(false);
        return await FollowAsync(request.Domain, incident, pollInterval, timeout, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Posts a third-party event's message to an existing incident (Update Incident Message, <c>POST /V1/TAF/Updated</c>).</summary>
    /// <param name="request">The event; its source and its incident id or task id are required.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes when NetBrain has it.</returns>
    public virtual Task UpdateIncidentAsync(NetBrainTafRequest request, CancellationToken cancellationToken = default)
    {
        TafOption option = Option(request) with
        {
            Source = Required(request.Source, "An incident update needs the request's Source."),
            Category = request.Category,
            NbIncidentId = request.IncidentId,
            TaskId = request.TaskId,
        };
        if (option.NbIncidentId is null && option.TaskId is null) throw new ArgumentException("An incident update needs the request's IncidentId or TaskId.", nameof(request));
        return Transport.SendAsync(NetBrainRequest.Post(Taf + "Updated").Body(new TafRequest(request.SpecificData, option), TriggeredAutomationJsonContext.Default.TafRequest), cancellationToken);
    }

    /// <summary>Answers a TAF task's state and its Network Intents' first results (Get Trigger Result, <c>POST /V1/TAF/Result</c>).</summary>
    /// <param name="taskId">The task id a trigger answered.</param>
    /// <param name="domain">Where the task runs; NetBrain's only domain when <see langword="null"/>.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The state and results.</returns>
    public virtual Task<NetBrainTafResult> GetResultAsync(string taskId, NetBrainTafDomain? domain = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(taskId);
        return ResultAsync("Result", taskId, TafOption.For(domain) with { TaskId = taskId }, cancellationToken);
    }

    /// <summary>
    /// Answers a TAF task's full results: repeat runs, follow-up diagnoses, Change Management runbooks and NetBrain's AI
    /// summary (Get Trigger Result V2, <c>POST /V1/TAF/ResultV2</c>, R11.1b and later).
    /// </summary>
    /// <param name="taskId">The task id a trigger answered.</param>
    /// <param name="excludeTaskIds">Tasks already read, as an earlier answer's <see cref="NetBrainTafResult.CurrentTaskIds"/> named them; none when <see langword="null"/>.</param>
    /// <param name="domain">Where the task runs; NetBrain's only domain when <see langword="null"/>.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The state and results.</returns>
    public virtual Task<NetBrainTafResult> GetResultV2Async(string taskId, IEnumerable<string>? excludeTaskIds = null, NetBrainTafDomain? domain = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(taskId);
        return ResultAsync("ResultV2", taskId, TafOption.For(domain) with { TaskId = taskId, ExcludeTaskIds = excludeTaskIds is null ? [] : [.. excludeTaskIds] }, cancellationToken);
    }

    /// <summary>Waits for a TAF task to stop running, asking <see cref="GetResultAsync"/> for its state, and answers its results.</summary>
    /// <param name="taskId">The task id a trigger answered.</param>
    /// <param name="domain">Where the task runs; NetBrain's only domain when <see langword="null"/>.</param>
    /// <param name="pollInterval">How often to ask; 5 seconds when <see langword="null"/>.</param>
    /// <param name="timeout">How long to wait in all; 30 minutes when <see langword="null"/>.</param>
    /// <param name="cancellationToken">Cancels the wait (the task goes on on the server).</param>
    /// <returns>The results once the task is finished, failed or aborted.</returns>
    /// <exception cref="TimeoutException">The task was still pending or running after <paramref name="timeout"/>.</exception>
    public virtual async Task<NetBrainTafResult> WaitAsync(string taskId, NetBrainTafDomain? domain = null, TimeSpan? pollInterval = null, TimeSpan? timeout = null, CancellationToken cancellationToken = default)
    {
        TimeSpan interval = pollInterval ?? TimeSpan.FromSeconds(5);
        TimeSpan limit = timeout ?? TimeSpan.FromMinutes(30);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(interval, TimeSpan.Zero, nameof(pollInterval));
        TimeProvider time = Transport.Time;
        using NetBrainPoll poll = new(interval, limit, time);
        while (true)
        {
            NetBrainTafResult result = await GetResultAsync(taskId, domain, cancellationToken).ConfigureAwait(false);
            NetBrainLog.TafTaskPolled(Transport.Logger, taskId, result.Status?.ToString() ?? "unknown");
            if (result.Status is not (NetBrainTafTaskStatus.Pending or NetBrainTafTaskStatus.Running)) return result;
            await poll.NextAsync(() => string.Create(CultureInfo.InvariantCulture, $"TAF task '{taskId}' was still {result.Status} after {limit}."), cancellationToken).ConfigureAwait(false);
        }
    }

    private Task<NetBrainTafResult> FollowAsync(NetBrainTafDomain? domain, NetBrainTafIncident incident, TimeSpan? pollInterval, TimeSpan? timeout, CancellationToken cancellationToken) =>
        incident.TaskId is { Length: > 0 } taskId
            ? WaitAsync(taskId, domain, pollInterval, timeout, cancellationToken)
            : throw new NetBrainApiException("NetBrain started no TAF task" + (incident.IncidentId is { } id ? " for incident '" + id + "'" : string.Empty) + "; check its Domain Mapping, IT System Mapping and incident types.");

    /// <summary>Answers a temporary Incident Portal access token (<c>POST /V1/portal-auth-ticket</c>).</summary>
    /// <param name="portalId">The Incident Portal record, such as an incident id a trigger answered.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The token, which its <see cref="NetBrainPortalTicket.ToString"/> leaves out.</returns>
    /// <remarks>Its reply's status code 0, as the example gives it, is read as success (docs/upstream-defects.md, NB-API-076).</remarks>
    public virtual async Task<NetBrainPortalTicket> GetPortalTicketAsync(string portalId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(portalId);
        PortalTicketEnvelope reply = await Transport.SendLenientAsync(NetBrainRequest.Post("/V1/portal-auth-ticket").Body(new PortalTicketRequest(portalId), TriggeredAutomationJsonContext.Default.PortalTicketRequest),
            TriggeredAutomationJsonContext.Default.PortalTicketEnvelope, cancellationToken).ConfigureAwait(false);
        return new NetBrainPortalTicket { PortalId = portalId, Ticket = reply.Ticket ?? throw new InvalidDataException("NetBrain answered no Incident Portal token.") };
    }

    /// <summary>Answers whether the signed-in user holds privileges (<c>POST /V1/CMDB/Users/checkPermission</c>).</summary>
    /// <param name="permissions">The privileges, named as the user management screens do with the spaces taken out and the first letter lowercase, such as <c>accessToLiveNetwork</c>.</param>
    /// <param name="tenantId">The tenant, for tenant and domain privileges.</param>
    /// <param name="domainId">The domain, for domain privileges.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>Each privilege and whether the user holds it.</returns>
    /// <remarks>Its reply's status code 0, as the example gives it, is read as success (docs/upstream-defects.md, NB-API-076).</remarks>
    public virtual async Task<IReadOnlyDictionary<string, bool>> CheckPermissionsAsync(IEnumerable<string> permissions, string? tenantId = null, string? domainId = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(permissions);
        List<string> names = [.. permissions.Distinct(StringComparer.Ordinal)];
        if (names.Count == 0) throw new ArgumentException("Name at least one privilege.", nameof(permissions));
        PermissionEnvelope reply = await Transport.SendLenientAsync(NetBrainRequest.Post("/V1/CMDB/Users/checkPermission").Body(new PermissionRequest(tenantId, domainId, names), TriggeredAutomationJsonContext.Default.PermissionRequest),
            TriggeredAutomationJsonContext.Default.PermissionEnvelope, cancellationToken).ConfigureAwait(false);
        return reply.Privileges ?? [];
    }

    /// <summary>Answers the API Triggered Task Report: the incidents API triggers made (<c>POST /V1/CMDB/Incident/list</c>, R11.1 and later).</summary>
    /// <param name="earliest">The earliest time (<c>timeRange.from</c>); no limit when <see langword="null"/>.</param>
    /// <param name="latest">The latest time (<c>timeRange.to</c>); no limit when <see langword="null"/>.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The incidents.</returns>
    /// <remarks>
    /// The incidents are read from <c>result.incidents</c>, where the example puts them, or from <c>incidents</c>; the
    /// example's reply carries <c>StatusCode</c> 200 and no 790200 (docs/upstream-defects.md, NB-API-077).
    /// </remarks>
    public virtual async Task<IReadOnlyList<NetBrainIncident>> GetIncidentReportAsync(DateTimeOffset? earliest = null, DateTimeOffset? latest = null, CancellationToken cancellationToken = default)
    {
        IncidentReportRequest body = new(earliest is null && latest is null ? null : new IncidentTimeRange(Utc(earliest), Utc(latest)));
        JsonElement reply = await Transport.SendRawAsync(NetBrainRequest.Post("/V1/CMDB/Incident/list").Body(body, TriggeredAutomationJsonContext.Default.IncidentReportRequest), cancellationToken).ConfigureAwait(false);
        JsonElement list = reply.ValueKind != JsonValueKind.Object ? default
            : reply.TryGetProperty("result", out JsonElement result) && result.ValueKind == JsonValueKind.Object && result.TryGetProperty("incidents", out JsonElement nested) ? nested
            : reply.TryGetProperty("incidents", out JsonElement flat) ? flat
            : default;
        return list.ValueKind == JsonValueKind.Array ? list.Deserialize(TriggeredAutomationJsonContext.Default.ListNetBrainIncident) ?? [] : [];
    }

    private static TafOption Option(NetBrainTafRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (request.SpecificData.ValueKind != JsonValueKind.Object) throw new ArgumentException("A TAF event's SpecificData is a JSON object.", nameof(request));
        return TafOption.For(request.Domain);
    }

    private static string Required(string? value, string message) =>
        string.IsNullOrWhiteSpace(value) ? throw new ArgumentException(message) : value;

    private Task<NetBrainTafIncident> IncidentAsync(string call, TafRequest body, CancellationToken cancellationToken) =>
        Transport.SendAsync(NetBrainRequest.Post(Taf + call).Body(body, TriggeredAutomationJsonContext.Default.TafRequest), TriggeredAutomationJsonContext.Default.TafIncidentEnvelope,
            static reply => reply.ToIncident(), cancellationToken);

    private Task<NetBrainTafResult> ResultAsync(string call, string taskId, TafOption option, CancellationToken cancellationToken) =>
        Transport.SendAsync(NetBrainRequest.Post(Taf + call).Body(new TafRequest(null, option), TriggeredAutomationJsonContext.Default.TafRequest), TriggeredAutomationJsonContext.Default.TafResultEnvelope,
            reply => reply.ToResult(taskId), cancellationToken);

    private static string? Utc(DateTimeOffset? time) =>
        (time is { } moment ? NetBrainValues.MomentText(moment) : null);
}
