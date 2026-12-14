// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Globalization;
using Community.NetBrain.Http;
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.ChangeAnalysis;

/// <summary>Exports Change Analysis reports (8.03 and later): what changed on devices over a time span, by data type, as a file.</summary>
public class NetBrainChangeAnalysisClient
{
    private const string Tasks = "/V1/CMDB/ChangeAnalysis/Export/Tasks";

    private readonly NetBrainTransport? _transport;

    /// <summary>Initializes a client for a mock, which overrides the members it uses.</summary>
    protected NetBrainChangeAnalysisClient()
    {
    }

    internal NetBrainChangeAnalysisClient(NetBrainTransport transport) => _transport = transport;

    private protected NetBrainTransport Transport =>
        _transport ?? throw new InvalidOperationException("This client was made for a mock; override the members the test uses.");

    /// <summary>Starts exporting a Change Analysis report (<c>POST /V1/CMDB/ChangeAnalysis/Export/Tasks</c>).</summary>
    /// <param name="report">The time span, data types and devices.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The export's task id.</returns>
    /// <remarks>
    /// Fields are sent camelCase and data types as a list of codes, as the sample code sends them; the page's example
    /// capitalizes them (docs/upstream-defects.md, NB-API-079). NetBrain refuses with 790210 when Change Analysis or a data
    /// type is not enabled, or the user cannot reach the devices.
    /// </remarks>
    public virtual Task<string> StartExportAsync(NetBrainChangeAnalysisExport report, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(report);
        if (report.DataTypes.Count == 0) throw new ArgumentException("A Change Analysis report needs at least one data type.", nameof(report));
        if (report.End < report.Start) throw new ArgumentException("A Change Analysis report's end comes before its start.", nameof(report));
        ChangeAnalysisExportRequest body = new(Utc(report.Start), Utc(report.End), report.DataTypes, report.DeviceIds);
        return Transport.SendAsync(NetBrainRequest.Post(Tasks).Body(body, ChangeAnalysisJsonContext.Default.ChangeAnalysisExportRequest), ChangeAnalysisJsonContext.Default.ChangeAnalysisTaskEnvelope,
            static reply => reply.TaskId ?? throw new InvalidDataException("NetBrain started a Change Analysis export but answered no task id."), cancellationToken);
    }

    /// <summary>Answers how far an export has got (<c>GET /V1/CMDB/ChangeAnalysis/Export/Tasks/{taskId}/Status</c>).</summary>
    /// <param name="taskId">The export's task id.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The files to process and processed.</returns>
    public virtual Task<NetBrainChangeAnalysisExportStatus> GetExportStatusAsync(string taskId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(taskId);
        return Transport.SendAsync(NetBrainRequest.Get(Tasks + "/{taskId}/Status").Route("taskId", taskId), ChangeAnalysisJsonContext.Default.ChangeAnalysisStatusEnvelope,
            reply => new NetBrainChangeAnalysisExportStatus { TaskId = taskId, FileTotal = reply.FileTotal ?? 0, FileProcessed = reply.FileProcessed ?? 0 }, cancellationToken);
    }

    /// <summary>Downloads an export's report to <paramref name="destination"/> (<c>GET /V1/CMDB/ChangeAnalysis/Export/Tasks/{taskId}/Download</c>).</summary>
    /// <param name="taskId">The export's task id.</param>
    /// <param name="destination">Where to write the report.</param>
    /// <param name="cancellationToken">Cancels the download.</param>
    /// <returns>The file name NetBrain gives, if any.</returns>
    public virtual Task<string?> DownloadAsync(string taskId, Stream destination, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(taskId);
        return Transport.DownloadAsync(NetBrainRequest.Get(Tasks + "/{taskId}/Download").Route("taskId", taskId), destination, cancellationToken);
    }

    /// <summary>Exports a Change Analysis report: starts the export, waits until every file is processed, and downloads it.</summary>
    /// <param name="report">The time span, data types and devices.</param>
    /// <param name="destination">Where to write the report.</param>
    /// <param name="pollInterval">How often to ask how far it has got; 3 seconds when <see langword="null"/>.</param>
    /// <param name="timeout">How long to wait in all; 30 minutes when <see langword="null"/>.</param>
    /// <param name="cancellationToken">Cancels the wait or the download.</param>
    /// <returns>The file name NetBrain gives, if any.</returns>
    /// <exception cref="TimeoutException">Files were still being processed after <paramref name="timeout"/>.</exception>
    public virtual async Task<string?> ExportAsync(NetBrainChangeAnalysisExport report, Stream destination, TimeSpan? pollInterval = null, TimeSpan? timeout = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(destination);
        TimeSpan interval = pollInterval ?? TimeSpan.FromSeconds(3);
        TimeSpan limit = timeout ?? TimeSpan.FromMinutes(30);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(interval, TimeSpan.Zero, nameof(pollInterval));
        string taskId = await StartExportAsync(report, cancellationToken).ConfigureAwait(false);
        TimeProvider time = Transport.Time;
        long started = time.GetTimestamp();
        while (true)
        {
            // The pause runs while the state is asked for, so polls start an interval apart however long a reply takes.
            Task pause = Task.Delay(interval, time, cancellationToken);
            NetBrainChangeAnalysisExportStatus status = await GetExportStatusAsync(taskId, cancellationToken).ConfigureAwait(false);
            NetBrainLog.ChangeAnalysisPolled(Transport.Logger, taskId, status.FileProcessed, status.FileTotal);
            if (status.IsDone) break;
            if (time.GetElapsedTime(started) >= limit)
                throw new TimeoutException(string.Create(CultureInfo.InvariantCulture, $"Change Analysis export '{taskId}' had processed {status.FileProcessed} of {status.FileTotal} files after {limit}."));
            await pause.ConfigureAwait(false);
        }
        return await DownloadAsync(taskId, destination, cancellationToken).ConfigureAwait(false);
    }

    private static string Utc(DateTimeOffset time) => time.UtcDateTime.ToString("yyyy-MM-dd'T'HH:mm:ss.fff'Z'", CultureInfo.InvariantCulture);
}
