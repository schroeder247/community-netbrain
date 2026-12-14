// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.DownloadLibraries;

/// <summary>
/// One NetBrain Download library, named by its id: what <see cref="NetBrainDownloadLibrariesClient"/>'s indexer answers,
/// without a call (ADR 0009 §6). Each method is the download libraries client's method for this library.
/// </summary>
/// <example>
/// <code>
/// NetBrainDownloadLibraryClient library = netbrain.DownloadLibraries[found.Id!];
/// await library.InstallAsync();
/// IReadOnlyList&lt;NetBrainDownloadTask&gt; tasks = await library.WaitAsync();
/// </code>
/// </example>
public class NetBrainDownloadLibraryClient
{
    private readonly NetBrainDownloadLibrariesClient? _libraries;

    /// <summary>Initializes a handle for a mock, which overrides the members it uses.</summary>
    protected NetBrainDownloadLibraryClient()
    {
        LibraryId = string.Empty;
    }

    internal NetBrainDownloadLibraryClient(NetBrainDownloadLibrariesClient libraries, string libraryId)
    {
        _libraries = libraries;
        LibraryId = libraryId;
    }

    /// <summary>Gets the library's id.</summary>
    public virtual string LibraryId { get; }

    private NetBrainDownloadLibrariesClient Libraries =>
        _libraries ?? throw new InvalidOperationException("This handle was made for a mock; override the members the test uses.");

    /// <summary>Lists the library's tasks with their install state and prerequisites.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The tasks.</returns>
    public virtual Task<IReadOnlyList<NetBrainDownloadTask>> GetTasksAsync(CancellationToken cancellationToken = default) => Libraries.GetTasksAsync(LibraryId, cancellationToken);

    /// <summary>Starts installing the library, or some of its tasks, with each task's default install variables.</summary>
    /// <param name="taskIds">The tasks; every task not deleted when <see langword="null"/> or empty.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The tasks being installed; follow them with <see cref="WaitAsync"/>.</returns>
    public virtual Task<IReadOnlyList<string>> InstallAsync(IEnumerable<string>? taskIds = null, CancellationToken cancellationToken = default) =>
        Libraries.InstallAsync(LibraryId, taskIds, cancellationToken);

    /// <summary>Starts uninstalling the library's installed tasks, or some of them.</summary>
    /// <param name="taskIds">The tasks; every installed task when <see langword="null"/> or empty.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The tasks being uninstalled, and those skipped as never installed.</returns>
    public virtual Task<NetBrainDownloadUninstallResult> UninstallAsync(IEnumerable<string>? taskIds = null, CancellationToken cancellationToken = default) =>
        Libraries.UninstallAsync(LibraryId, taskIds, cancellationToken);

    /// <summary>Installs the library, or some of its tasks, and waits until nothing runs on it.</summary>
    /// <param name="taskIds">The tasks; every task not deleted when <see langword="null"/> or empty.</param>
    /// <param name="pollInterval">How often to ask; 10 seconds when <see langword="null"/>.</param>
    /// <param name="timeout">How long to wait in all; 1 hour when <see langword="null"/>.</param>
    /// <param name="cancellationToken">Cancels the call or the wait (a started install goes on on the server).</param>
    /// <returns>The library's tasks, whose states tell how the install went.</returns>
    /// <exception cref="TimeoutException">The install was still running after <paramref name="timeout"/>.</exception>
    public virtual Task<IReadOnlyList<NetBrainDownloadTask>> InstallAndWaitAsync(IEnumerable<string>? taskIds = null, TimeSpan? pollInterval = null, TimeSpan? timeout = null, CancellationToken cancellationToken = default) =>
        Libraries.InstallAndWaitAsync(LibraryId, taskIds, pollInterval, timeout, cancellationToken);

    /// <summary>Uninstalls the library's installed tasks, or some of them, and waits until nothing runs on it.</summary>
    /// <param name="taskIds">The tasks; every installed task when <see langword="null"/> or empty.</param>
    /// <param name="pollInterval">How often to ask; 10 seconds when <see langword="null"/>.</param>
    /// <param name="timeout">How long to wait in all; 1 hour when <see langword="null"/>.</param>
    /// <param name="cancellationToken">Cancels the call or the wait (a started uninstall goes on on the server).</param>
    /// <returns>The library's tasks, whose states tell how the uninstall went.</returns>
    /// <exception cref="TimeoutException">The uninstall was still running after <paramref name="timeout"/>.</exception>
    public virtual Task<IReadOnlyList<NetBrainDownloadTask>> UninstallAndWaitAsync(IEnumerable<string>? taskIds = null, TimeSpan? pollInterval = null, TimeSpan? timeout = null, CancellationToken cancellationToken = default) =>
        Libraries.UninstallAndWaitAsync(LibraryId, taskIds, pollInterval, timeout, cancellationToken);

    /// <summary>Answers whether an install or uninstall of the library is running.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>What is running.</returns>
    public virtual Task<NetBrainDownloadActivity> GetActivityAsync(CancellationToken cancellationToken = default) => Libraries.GetActivityAsync(LibraryId, cancellationToken);

    /// <summary>Waits until nothing runs on the library, then answers its tasks.</summary>
    /// <param name="pollInterval">How often to ask; 10 seconds when <see langword="null"/>.</param>
    /// <param name="timeout">How long to wait in all; 1 hour when <see langword="null"/>.</param>
    /// <param name="cancellationToken">Cancels the wait (the install goes on on the server).</param>
    /// <returns>The library's tasks.</returns>
    /// <exception cref="TimeoutException">An install or uninstall was still running after <paramref name="timeout"/>.</exception>
    public virtual Task<IReadOnlyList<NetBrainDownloadTask>> WaitAsync(TimeSpan? pollInterval = null, TimeSpan? timeout = null, CancellationToken cancellationToken = default) =>
        Libraries.WaitAsync(LibraryId, pollInterval, timeout, cancellationToken);

    /// <summary>Answers the library's id.</summary>
    /// <returns>The id.</returns>
    public override string ToString() => LibraryId;
}
