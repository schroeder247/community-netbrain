// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Globalization;
using Community.NetBrain.Http;
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.DownloadLibraries;

/// <summary>
/// Installs NetBrain Download libraries into the domain (R13.0.1 and later), as the NetBrain Download page does: libraries,
/// their tasks with install state and prerequisites, installs and uninstalls, and whether one is running. Needs Shared
/// Resource Management in the current domain; one library installs at a time.
/// </summary>
public class NetBrainDownloadLibrariesClient
{
    private const string Libraries = "/V1/NBDownload/Libraries";

    private readonly NetBrainTransport? _transport;

    /// <summary>Initializes a client for a mock, which overrides the members it uses.</summary>
    protected NetBrainDownloadLibrariesClient()
    {
    }

    internal NetBrainDownloadLibrariesClient(NetBrainTransport transport) => _transport = transport;

    private protected NetBrainTransport Transport =>
        _transport ?? throw new InvalidOperationException("This client was made for a mock; override the members the test uses.");

    /// <summary>Gets a handle on the library <paramref name="libraryId"/>; no call is made until one of its methods is.</summary>
    /// <param name="libraryId">The library's id.</param>
    /// <returns>The handle.</returns>
    public virtual NetBrainDownloadLibraryClient this[string libraryId]
    {
        get
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(libraryId);
            return new NetBrainDownloadLibraryClient(this, libraryId);
        }
    }

    /// <summary>Lists the libraries visible in the domain, newest first (<c>GET /V1/NBDownload/Libraries</c>).</summary>
    /// <param name="name">Only the library of this exact name, case ignored; every library when <see langword="null"/>.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The libraries; none when no name matches.</returns>
    public virtual Task<IReadOnlyList<NetBrainDownloadLibrary>> GetLibrariesAsync(string? name = null, CancellationToken cancellationToken = default) =>
        Transport.SendAsync(NetBrainRequest.Get(Libraries).Query("name", string.IsNullOrEmpty(name) ? null : name), DownloadLibrariesJsonContext.Default.DownloadLibrariesEnvelope,
            static reply => (IReadOnlyList<NetBrainDownloadLibrary>)(reply.Libraries ?? []), cancellationToken);

    /// <summary>Lists a library's tasks with their install state and prerequisites (<c>GET /V1/NBDownload/Libraries/{libraryId}/Tasks</c>).</summary>
    /// <param name="libraryId">The library's id.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The tasks.</returns>
    public virtual Task<IReadOnlyList<NetBrainDownloadTask>> GetTasksAsync(string libraryId, CancellationToken cancellationToken = default) =>
        Transport.SendAsync(Library(NetBrainRequest.Get(Libraries + "/{libraryId}/Tasks"), libraryId), DownloadLibrariesJsonContext.Default.DownloadTasksEnvelope,
            static reply => (IReadOnlyList<NetBrainDownloadTask>)(reply.Tasks ?? []), cancellationToken);

    /// <summary>Starts installing a library, or some of its tasks, with each task's default install variables (<c>POST /V1/NBDownload/Libraries/{libraryId}/Install</c>).</summary>
    /// <param name="libraryId">The library's id.</param>
    /// <param name="taskIds">The tasks; every task not deleted when <see langword="null"/> or empty. Their prerequisites must be among them or installed.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The tasks being installed; follow them with <see cref="WaitAsync"/>.</returns>
    public virtual Task<IReadOnlyList<string>> InstallAsync(string libraryId, IEnumerable<string>? taskIds = null, CancellationToken cancellationToken = default) =>
        Transport.SendAsync(Library(NetBrainRequest.Post(Libraries + "/{libraryId}/Install"), libraryId).Body(Tasks(taskIds), DownloadLibrariesJsonContext.Default.DownloadTasksRequest),
            DownloadLibrariesJsonContext.Default.DownloadStartedEnvelope, static reply => (IReadOnlyList<string>)(reply.TaskIds ?? []), cancellationToken);

    /// <summary>Starts uninstalling a library's installed tasks, or some of them (<c>POST /V1/NBDownload/Libraries/{libraryId}/Uninstall</c>).</summary>
    /// <param name="libraryId">The library's id.</param>
    /// <param name="taskIds">The tasks; every installed task when <see langword="null"/> or empty.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The tasks being uninstalled, and those skipped as never installed.</returns>
    public virtual Task<NetBrainDownloadUninstall> UninstallAsync(string libraryId, IEnumerable<string>? taskIds = null, CancellationToken cancellationToken = default) =>
        Transport.SendAsync(Library(NetBrainRequest.Post(Libraries + "/{libraryId}/Uninstall"), libraryId).Body(Tasks(taskIds), DownloadLibrariesJsonContext.Default.DownloadTasksRequest),
            DownloadLibrariesJsonContext.Default.DownloadStartedEnvelope, static reply => new NetBrainDownloadUninstall { TaskIds = reply.TaskIds ?? [], IgnoredTaskIds = reply.IgnoredTaskIds ?? [] }, cancellationToken);

    /// <summary>Answers whether an install or uninstall of a library is running, however it was started (<c>GET /V1/NBDownload/Libraries/{libraryId}/Status</c>).</summary>
    /// <param name="libraryId">The library's id.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>What is running.</returns>
    public virtual Task<NetBrainDownloadActivity> GetActivityAsync(string libraryId, CancellationToken cancellationToken = default) =>
        Transport.SendAsync(Library(NetBrainRequest.Get(Libraries + "/{libraryId}/Status"), libraryId), DownloadLibrariesJsonContext.Default.DownloadActivityEnvelope,
            static reply => (NetBrainDownloadActivity)(reply.Activity ?? 0), cancellationToken);

    /// <summary>Waits until nothing runs on a library, then answers its tasks, whose states tell how the install or uninstall went.</summary>
    /// <param name="libraryId">The library's id.</param>
    /// <param name="pollInterval">How often to ask; 10 seconds when <see langword="null"/>.</param>
    /// <param name="timeout">How long to wait in all; 1 hour when <see langword="null"/>.</param>
    /// <param name="cancellationToken">Cancels the wait (the install goes on on the server).</param>
    /// <returns>The library's tasks.</returns>
    /// <exception cref="TimeoutException">An install or uninstall was still running after <paramref name="timeout"/>.</exception>
    public virtual async Task<IReadOnlyList<NetBrainDownloadTask>> WaitAsync(string libraryId, TimeSpan? pollInterval = null, TimeSpan? timeout = null, CancellationToken cancellationToken = default)
    {
        TimeSpan interval = pollInterval ?? TimeSpan.FromSeconds(10);
        TimeSpan limit = timeout ?? TimeSpan.FromHours(1);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(interval, TimeSpan.Zero, nameof(pollInterval));
        TimeProvider time = Transport.Time;
        long started = time.GetTimestamp();
        while (true)
        {
            // The pause runs while the state is asked for, so polls start an interval apart however long a reply takes.
            Task pause = Task.Delay(interval, time, cancellationToken);
            NetBrainDownloadActivity activity = await GetActivityAsync(libraryId, cancellationToken).ConfigureAwait(false);
            NetBrainLog.DownloadLibraryPolled(Transport.Logger, libraryId, activity.ToString());
            if (activity == NetBrainDownloadActivity.Idle) return await GetTasksAsync(libraryId, cancellationToken).ConfigureAwait(false);
            if (time.GetElapsedTime(started) >= limit)
                throw new TimeoutException(string.Create(CultureInfo.InvariantCulture, $"NetBrain Download library '{libraryId}' was still {activity} after {limit}."));
            await pause.ConfigureAwait(false);
        }
    }

    private static NetBrainRequest Library(NetBrainRequest request, string libraryId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(libraryId);
        return request.Route("libraryId", libraryId);
    }

    private static DownloadTasksRequest Tasks(IEnumerable<string>? taskIds)
    {
        if (taskIds is null) return new(null);
        List<string> list = [.. taskIds.Where(t => !string.IsNullOrWhiteSpace(t)).Distinct(StringComparer.Ordinal)];
        return new(list.Count > 0 ? list : null);
    }
}
