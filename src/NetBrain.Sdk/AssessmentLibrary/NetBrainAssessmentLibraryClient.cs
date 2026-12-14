// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Globalization;
using Community.NetBrain.Http;
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.AssessmentLibrary;

/// <summary>
/// Works the Golden Assessment Library of the current domain (GES, R13.0.1 and later), as the Assessment Library page
/// does: its assets, and the analyze, generate and uninstall tasks that run on them. Install the library with NetBrain
/// Download first; one task of each kind runs in a domain at a time (794001 otherwise).
/// </summary>
public class NetBrainAssessmentLibraryClient
{
    private const string Library = "/V1/GES/Assessment-Library/";

    /// <summary>The status code with which NetBrain answers a task it does not show yet.</summary>
    private const int NotVisibleYet = 791006;
    private static readonly TimeSpan s_notVisibleFor = TimeSpan.FromSeconds(30);

    private readonly NetBrainTransport? _transport;

    /// <summary>Initializes a client for a mock, which overrides the members it uses.</summary>
    protected NetBrainAssessmentLibraryClient()
    {
    }

    internal NetBrainAssessmentLibraryClient(NetBrainTransport transport) => _transport = transport;

    private protected NetBrainTransport Transport =>
        _transport ?? throw new InvalidOperationException("This client was made for a mock; override the members the test uses.");

    /// <summary>Lists the library's assets as assessment features with their rules (<c>GET /V1/GES/Assessment-Library/Assets</c>).</summary>
    /// <param name="selection">Library versions and AFs to narrow to; every asset when <see langword="null"/>.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The AFs, in the page's order.</returns>
    public virtual Task<IReadOnlyList<NetBrainAssessmentAsset>> ListAssetsAsync(NetBrainAssessmentSelection? selection = null, CancellationToken cancellationToken = default)
    {
        NetBrainRequest request = NetBrainRequest.Get(Library + "Assets")
            .Query("libraryVersions", Values(selection?.LibraryVersions, "selection"))
            .Query("afIds", Values(selection?.AfIds, "selection"));
        return Transport.SendAsync(request, AssessmentLibraryJsonContext.Default.AssessmentAssetsEnvelope, static reply => (IReadOnlyList<NetBrainAssessmentAsset>)(reply.Assets ?? []), cancellationToken);
    }

    /// <summary>Starts analyzing which devices each selected asset applies to, on the live network (<c>POST /V1/GES/Assessment-Library/Analyze</c>).</summary>
    /// <param name="selection">Which assets; every eligible asset when <see langword="null"/>.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The task's id, for <see cref="WaitAsync"/>.</returns>
    public virtual Task<string> AnalyzeAsync(NetBrainAssessmentSelection? selection = null, CancellationToken cancellationToken = default) =>
        StartAsync("Analyze", new AssessmentTaskRequest(Values(selection?.LibraryVersions, nameof(selection)), Values(selection?.AfIds, nameof(selection)), null, null, null, null, null, null), cancellationToken);

    /// <summary>Starts installing the selected assets and generating golden assets from them, on the live network (<c>POST /V1/GES/Assessment-Library/Generate</c>); a full library can take more than an hour.</summary>
    /// <param name="options">Which assets, and how; NetBrain's defaults when <see langword="null"/>.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The task's id, for <see cref="WaitAsync"/>.</returns>
    public virtual Task<string> GenerateAsync(NetBrainAssessmentGenerate? options = null, CancellationToken cancellationToken = default)
    {
        options ??= new NetBrainAssessmentGenerate();
        AssessmentTaskRequest body = new(Values(options.Selection?.LibraryVersions, nameof(options)), Values(options.Selection?.AfIds, nameof(options)), null,
            options.RequireRelevantDevice, options.VerifyGoldenConfig, options.RunMemberIntent, options.ImportAIInsight, options.OverwriteLocalModified);
        return StartAsync("Generate", body, cancellationToken);
    }

    /// <summary>Starts uninstalling installed assessment assets from the domain (<c>POST /V1/GES/Assessment-Library/Uninstall</c>); the library stays in NetBrain Download.</summary>
    /// <param name="selection">Which assets: at least one selector, and not both kinds of version.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The task's id, for <see cref="WaitAsync"/>.</returns>
    public virtual Task<string> UninstallAsync(NetBrainAssessmentUninstall selection, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(selection);
        if (selection.LocalVersions.Count > 0 && selection.LibraryVersions.Count > 0)
            throw new ArgumentException("Name local versions or library versions, not both.", nameof(selection));
        if (selection.LocalVersions.Count == 0 && selection.LibraryVersions.Count == 0 && selection.AfIds.Count == 0)
            throw new ArgumentException("Name versions or assessment features to uninstall; uninstalling everything this way is refused.", nameof(selection));
        AssessmentTaskRequest body = new(Values(selection.LibraryVersions, nameof(selection)), Values(selection.AfIds, nameof(selection)), Values(selection.LocalVersions, nameof(selection)),
            null, null, null, null, null);
        return StartAsync("Uninstall", body, cancellationToken);
    }

    /// <summary>Answers a task's state (<c>GET /V1/GES/Assessment-Library/Tasks/{taskId}/Status</c>); for a few seconds after a task starts NetBrain answers 791006.</summary>
    /// <param name="taskId">The task's id.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The state.</returns>
    public virtual Task<NetBrainAssessmentTask> GetTaskAsync(string taskId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(taskId);
        return Transport.SendAsync(NetBrainRequest.Get(Library + "Tasks/{taskId}/Status").Route("taskId", taskId), AssessmentLibraryJsonContext.Default.AssessmentTaskEnvelope,
            reply => new NetBrainAssessmentTask(reply.TaskId ?? taskId, reply.Status), cancellationToken);
    }

    /// <summary>Waits for a task to end, reading 791006 as "not visible yet" for its first 30 seconds, as the page's example waits.</summary>
    /// <param name="taskId">The task's id.</param>
    /// <param name="polling">How often to ask and how long to wait; every 10 seconds for up to 2 hours when unset.</param>
    /// <param name="cancellationToken">Cancels the wait (the task goes on on the server).</param>
    /// <returns>The ended task's state.</returns>
    /// <exception cref="TimeoutException">The task was still running after the polling timeout.</exception>
    public virtual Task<NetBrainAssessmentTask> WaitAsync(string taskId, NetBrainPollingOptions? polling = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(taskId);
        return NetBrainPoller.PollAsync(Transport.Time, polling, TimeSpan.FromSeconds(10), TimeSpan.FromHours(2), "Assessment Library task '" + taskId + "'",
            async (_, elapsed, ct) =>
            {
                NetBrainAssessmentTask? task;
                try
                {
                    task = await GetTaskAsync(taskId, ct).ConfigureAwait(false);
                }
                catch (NetBrainApiException refusal) when (refusal.StatusCode == NotVisibleYet && elapsed < s_notVisibleFor)
                {
                    task = null;
                }
                string state = task?.Status ?? "not visible yet";
                NetBrainLog.AssessmentTaskPolled(Transport.Logger, taskId, state);
                return task is { IsEnded: true } ? NetBrainPoll<NetBrainAssessmentTask>.Done(task, state) : NetBrainPoll<NetBrainAssessmentTask>.Pending(state);
            }, cancellationToken);
    }

    private Task<string> StartAsync(string call, AssessmentTaskRequest body, CancellationToken cancellationToken) =>
        Transport.SendAsync(NetBrainRequest.Post(Library + call).Body(body, AssessmentLibraryJsonContext.Default.AssessmentTaskRequest), AssessmentLibraryJsonContext.Default.AssessmentStartedEnvelope,
            reply => reply.TaskId ?? throw new InvalidDataException("NetBrain started the " + call + " task but answered no task id."), cancellationToken);

    private static List<string>? Values(IReadOnlyList<string>? values, string parameter)
    {
        if (values is null || values.Count == 0) return null;
        if (values.Any(string.IsNullOrWhiteSpace)) throw new ArgumentException("A version or id is blank; NetBrain refuses the whole call for it.", parameter);
        return [.. values.Distinct(StringComparer.Ordinal)];
    }
}
