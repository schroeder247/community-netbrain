// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Globalization;
using System.Text.Json;
using Community.NetBrain.Http;
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.TafLite;

/// <summary>
/// Runs TAF Lite (R12 and later): the Network Intent columns of an ADT view that has been added to TAF Lite, run by its
/// endpoint and pass key, their results, the view's rows, a Network Intent's latest results, and the zip files results
/// come in. Running and reading through an endpoint needs a PA licence; the latest results and downloads do not.
/// </summary>
public class NetBrainTafLiteClient
{
    private const string Lite = "/V3/TAF/Lite/";

    private readonly NetBrainTransport? _transport;

    /// <summary>Initializes a client for a mock, which overrides the members it uses.</summary>
    protected NetBrainTafLiteClient()
    {
    }

    internal NetBrainTafLiteClient(NetBrainTransport transport) => _transport = transport;

    private protected NetBrainTransport Transport =>
        _transport ?? throw new InvalidOperationException("This client was made for a mock; override the members the test uses.");

    /// <summary>Runs an ADT view's Network Intent columns (<c>POST /V3/TAF/Lite/run</c>).</summary>
    /// <param name="run">The endpoint, pass key, rows and columns.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The task's id, for <see cref="GetStatusAsync"/>.</returns>
    public virtual Task<string> RunAsync(NetBrainTafLiteRun run, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(run);
        ArgumentException.ThrowIfNullOrWhiteSpace(run.Endpoint, nameof(run));
        ArgumentException.ThrowIfNullOrEmpty(run.PassKey, nameof(run));
        TafLiteRunRequest body = new(run.Endpoint, run.PassKey, run.FilterDevices, run.IntentColumns,
            new TafLiteRunOption(run.RawData, (int?)run.DataSource, run.RowFilter.Count == 0 ? null : run.RowFilter, run.MaxIntentColumns));
        return Transport.SendAsync(NetBrainRequest.Post(Lite + "run").Body(body, TafLiteJsonContext.Default.TafLiteRunRequest), TafLiteJsonContext.Default.TafLiteTaskEnvelope,
            static reply => reply.TaskId ?? throw new InvalidDataException("NetBrain started a TAF Lite task but answered no task id."), cancellationToken);
    }

    /// <summary>Answers a TAF Lite task's state and the Network Intents it ran (<c>POST /V3/TAF/Lite/result</c>).</summary>
    /// <param name="endpoint">The ADT view's endpoint.</param>
    /// <param name="taskId">The id <see cref="RunAsync"/> answered.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The state, and each intent's result id once the task is finished.</returns>
    public virtual Task<NetBrainTafLiteStatus> GetStatusAsync(string endpoint, string taskId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(endpoint);
        ArgumentException.ThrowIfNullOrWhiteSpace(taskId);
        return Transport.SendAsync(NetBrainRequest.Post(Lite + "result").Body(new TafLiteStatusRequest(endpoint, taskId), TafLiteJsonContext.Default.TafLiteStatusRequest),
            TafLiteJsonContext.Default.TafLiteStatusEnvelope, reply => reply.ToStatus(taskId), cancellationToken);
    }

    /// <summary>Runs an ADT view's Network Intent columns and waits for the task to finish.</summary>
    /// <param name="run">The endpoint, pass key, rows and columns.</param>
    /// <param name="pollInterval">How often to ask for the state; 5 seconds when <see langword="null"/>.</param>
    /// <param name="timeout">How long to wait in all; 30 minutes when <see langword="null"/>.</param>
    /// <param name="cancellationToken">Cancels the wait (the task goes on on the server).</param>
    /// <returns>The finished task's intents, with their result ids.</returns>
    /// <exception cref="TimeoutException">The task was not finished after <paramref name="timeout"/>.</exception>
    public virtual async Task<NetBrainTafLiteStatus> RunAndWaitAsync(NetBrainTafLiteRun run, TimeSpan? pollInterval = null, TimeSpan? timeout = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(run);
        TimeSpan interval = pollInterval ?? TimeSpan.FromSeconds(5);
        TimeSpan limit = timeout ?? TimeSpan.FromMinutes(30);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(interval, TimeSpan.Zero, nameof(pollInterval));
        string taskId = await RunAsync(run, cancellationToken).ConfigureAwait(false);
        TimeProvider time = Transport.Time;
        long started = time.GetTimestamp();
        while (true)
        {
            // The pause runs while the state is asked for, so polls start an interval apart however long a reply takes.
            Task pause = Task.Delay(interval, time, cancellationToken);
            NetBrainTafLiteStatus status = await GetStatusAsync(run.Endpoint, taskId, cancellationToken).ConfigureAwait(false);
            NetBrainLog.TafLiteTaskPolled(Transport.Logger, taskId, status.Status?.ToString() ?? "unknown");
            if (status.Status == NetBrainTafLiteTaskStatus.Finished) return status;
            if (time.GetElapsedTime(started) >= limit)
                throw new TimeoutException(string.Create(CultureInfo.InvariantCulture, $"TAF Lite task '{taskId}' was still {status.Status} after {limit}."));
            await pause.ConfigureAwait(false);
        }
    }

    /// <summary>Answers a Network Intent result of a TAF Lite task (<c>POST /V3/TAF/Lite/result/datas</c>).</summary>
    /// <param name="endpoint">The ADT view's endpoint.</param>
    /// <param name="resultId">An intent's result id, from <see cref="GetStatusAsync"/>.</param>
    /// <param name="outputs">Which parts to answer; every part when <see langword="null"/> or empty.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The results; a result may carry only a download ticket, for <see cref="DownloadAsync"/>.</returns>
    /// <remarks>
    /// <c>output</c> is sent as the examples send it (the table leaves it out); the results are read as a list or as one
    /// object (docs/upstream-defects.md, NB-API-078).
    /// </remarks>
    public virtual async Task<IReadOnlyList<NetBrainIntentResult>> GetIntentResultsAsync(string endpoint, string resultId, IEnumerable<NetBrainIntentOutput>? outputs = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(endpoint);
        ArgumentException.ThrowIfNullOrWhiteSpace(resultId);
        IntentResultRequest body = new(endpoint, resultId, Outputs(outputs));
        return Results(await Transport.SendRawAsync(NetBrainRequest.Post(Lite + "result/datas").Body(body, TafLiteJsonContext.Default.IntentResultRequest), cancellationToken).ConfigureAwait(false));
    }

    /// <summary>Answers a Network Intent's latest results, whatever ran it (<c>POST /V3/CMDB/NI/result</c>).</summary>
    /// <param name="intentIdOrPath">The intent's id or path, such as <c>Public\ni1</c>.</param>
    /// <param name="earliest">The earliest run time (<c>startTime</c>); no limit when <see langword="null"/>.</param>
    /// <param name="latest">The latest run time (<c>endTime</c>); no limit when <see langword="null"/>.</param>
    /// <param name="outputs">Which parts to answer; every part when <see langword="null"/> or empty.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The results; a result may carry only a download ticket, for <see cref="DownloadAsync"/>.</returns>
    public virtual async Task<IReadOnlyList<NetBrainIntentResult>> GetLatestIntentResultsAsync(string intentIdOrPath, DateTimeOffset? earliest = null, DateTimeOffset? latest = null,
        IEnumerable<NetBrainIntentOutput>? outputs = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(intentIdOrPath);
        LatestIntentResultRequest body = new(intentIdOrPath, Utc(earliest), Utc(latest), Outputs(outputs));
        return Results(await Transport.SendRawAsync(NetBrainRequest.Post("/V3/CMDB/NI/result").Body(body, TafLiteJsonContext.Default.LatestIntentResultRequest), cancellationToken).ConfigureAwait(false));
    }

    /// <summary>Answers a page of an ADT view's rows (<c>POST /V3/TAF/Lite/adt/data</c>).</summary>
    /// <param name="query">The endpoint, pass key, rows, columns and page.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The columns and rows.</returns>
    public virtual Task<NetBrainAdtData> GetAdtDataAsync(NetBrainAdtQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        ArgumentException.ThrowIfNullOrWhiteSpace(query.Endpoint, nameof(query));
        ArgumentException.ThrowIfNullOrEmpty(query.PassKey, nameof(query));
        AdtDataRequest body = new(query.Endpoint, query.PassKey, query.FilterDevices, query.Columns.Count == 0 ? null : query.Columns,
            new AdtDataOption(query.AutoRefresh, query.RowFilter.Count == 0 ? null : query.RowFilter, query.PageSize, query.PageNumber));
        return Transport.SendAsync(NetBrainRequest.Post(Lite + "adt/data").Body(body, TafLiteJsonContext.Default.AdtDataRequest), TafLiteJsonContext.Default.AdtDataEnvelope,
            static reply => reply.ToData(), cancellationToken);
    }

    /// <summary>Downloads a zip file of results (<c>GET /V3/download?dl_ticket=</c>) to <paramref name="destination"/>.</summary>
    /// <param name="downloadTicketId">The ticket a result answered.</param>
    /// <param name="destination">Where to write the file.</param>
    /// <param name="cancellationToken">Cancels the download.</param>
    /// <returns>The file name NetBrain gives, if any.</returns>
    public virtual Task<string?> DownloadAsync(string downloadTicketId, Stream destination, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(downloadTicketId);
        return Transport.DownloadAsync(NetBrainRequest.Get("/V3/download").Query("dl_ticket", downloadTicketId), destination, cancellationToken);
    }

    private static int[] Outputs(IEnumerable<NetBrainIntentOutput>? outputs)
    {
        int[] chosen = [.. (outputs ?? []).Distinct().Select(o => (int)o)];
        // Every part is every value, as the examples send it: 0 ("all") leaves the raw data out.
        return chosen.Length == 0 ? [.. Enum.GetValues<NetBrainIntentOutput>().Select(o => (int)o)] : chosen;
    }

    private static List<NetBrainIntentResult> Results(JsonElement reply)
    {
        IEnumerable<JsonElement> items = reply.ValueKind switch
        {
            JsonValueKind.Array => reply.EnumerateArray(),
            JsonValueKind.Object when reply.TryGetProperty("niId", out _) || reply.TryGetProperty("niResultId", out _) || reply.TryGetProperty("downloadTicketId", out _) => [reply],
            JsonValueKind.Object => reply.EnumerateObject().Select(p => p.Value).FirstOrDefault(v => v.ValueKind == JsonValueKind.Array) is { ValueKind: JsonValueKind.Array } list ? list.EnumerateArray() : [],
            _ => [],
        };
        return [.. items.Where(e => e.ValueKind == JsonValueKind.Object).Select(e => (e.Deserialize(TafLiteJsonContext.Default.IntentResultWire) ?? new IntentResultWire()).ToResult())];
    }

    private static string? Utc(DateTimeOffset? time) =>
        time?.UtcDateTime.ToString("yyyy-MM-dd'T'HH:mm:ss.fff'Z'", CultureInfo.InvariantCulture);
}
