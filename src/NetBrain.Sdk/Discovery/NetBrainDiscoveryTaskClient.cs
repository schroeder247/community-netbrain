// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Net;

namespace Community.NetBrain.Discovery;

/// <summary>
/// One discovery task, named by its id or name: what <see cref="NetBrainDiscoveryClient"/>'s indexer answers, without a
/// call (ADR 0009 §6). Each method is the discovery client's method for this task.
/// </summary>
/// <example>
/// <code>
/// NetBrainDiscoveryTaskClient nightly = netbrain.Discovery["Nightly"];
/// await nightly.AddSeedsAsync(["10.8.1.51"]);
/// IReadOnlyList&lt;NetBrainDiscoveryResult&gt; found = await nightly.RunAndWaitAsync();
/// </code>
/// </example>
public class NetBrainDiscoveryTaskClient
{
    private readonly NetBrainDiscoveryClient? _discovery;

    /// <summary>Initializes a handle for a mock, which overrides the members it uses.</summary>
    protected NetBrainDiscoveryTaskClient()
    {
        IdOrName = string.Empty;
    }

    internal NetBrainDiscoveryTaskClient(NetBrainDiscoveryClient discovery, string idOrName)
    {
        _discovery = discovery;
        IdOrName = idOrName;
    }

    /// <summary>Gets the task's id or name, as the handle was asked for.</summary>
    public virtual string IdOrName { get; }

    private NetBrainDiscoveryClient Discovery =>
        _discovery ?? throw new InvalidOperationException("This handle was made for a mock; override the members the test uses.");

    /// <summary>Answers the task, from the tasks NetBrain lists.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The task.</returns>
    /// <exception cref="NetBrainNotFoundException">NetBrain lists no task with this id or name.</exception>
    public virtual Task<NetBrainDiscoveryTask> GetAsync(CancellationToken cancellationToken = default) => Discovery.GetAsync(IdOrName, cancellationToken);

    /// <summary>Answers the task, from the tasks NetBrain lists, or <see langword="null"/> when it lists none with this id or name.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The task, or <see langword="null"/>.</returns>
    public virtual Task<NetBrainDiscoveryTask?> FindAsync(CancellationToken cancellationToken = default) => Discovery.FindAsync(IdOrName, cancellationToken);

    /// <summary>Deletes the task.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes when NetBrain has deleted it.</returns>
    public virtual Task DeleteAsync(CancellationToken cancellationToken = default) => Discovery.DeleteAsync(IdOrName, cancellationToken);

    /// <summary>Answers the task's seed addresses.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The addresses.</returns>
    public virtual Task<IReadOnlyList<string>> GetSeedsAsync(CancellationToken cancellationToken = default) => Discovery.GetSeedsAsync(IdOrName, cancellationToken);

    /// <summary>Adds seeds to the task.</summary>
    /// <param name="seeds">The seeds.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes when NetBrain has added them.</returns>
    public virtual Task AddSeedsAsync(IReadOnlyList<NetBrainDiscoverySeed> seeds, CancellationToken cancellationToken = default) =>
        Discovery.AddSeedsAsync(IdOrName, seeds, cancellationToken);

    /// <summary>Adds seed addresses to the task, to be reached with the network settings NetBrain has.</summary>
    /// <param name="managementIps">The devices' management addresses, or (R12.3 and later) subnets.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes when NetBrain has added them.</returns>
    public virtual Task AddSeedsAsync(IReadOnlyList<string> managementIps, CancellationToken cancellationToken = default) =>
        Discovery.AddSeedsAsync(IdOrName, managementIps, cancellationToken);

    /// <summary>Removes seed addresses from the task.</summary>
    /// <param name="managementIps">The addresses to remove: at least one.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes when NetBrain has removed them.</returns>
    public virtual Task RemoveSeedsAsync(IReadOnlyList<string> managementIps, CancellationToken cancellationToken = default) =>
        Discovery.RemoveSeedsAsync(IdOrName, managementIps, cancellationToken);

    /// <summary>Removes every seed address of the task.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes when NetBrain has removed them.</returns>
    public virtual Task RemoveAllSeedsAsync(CancellationToken cancellationToken = default) => Discovery.RemoveAllSeedsAsync(IdOrName, cancellationToken);

    /// <summary>Answers the task's state.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The state.</returns>
    public virtual Task<NetBrainDiscoveryTaskStatus> GetStatusAsync(CancellationToken cancellationToken = default) => Discovery.GetStatusAsync(IdOrName, cancellationToken);

    /// <summary>Answers what the task's last run found.</summary>
    /// <param name="managementIps">Only these devices' management addresses, or <see langword="null"/> for all.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>One result per address.</returns>
    public virtual Task<IReadOnlyList<NetBrainDiscoveryResult>> GetResultsAsync(IReadOnlyList<IPAddress>? managementIps = null, CancellationToken cancellationToken = default) =>
        Discovery.GetResultsAsync(IdOrName, managementIps, cancellationToken);

    /// <summary>Answers the live access log of the task's devices.</summary>
    /// <param name="managementIps">Only these devices' management addresses, or <see langword="null"/> for all.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>One log per device.</returns>
    public virtual Task<IReadOnlyList<NetBrainDiscoveryLiveLog>> GetLiveAccessLogAsync(IReadOnlyList<IPAddress>? managementIps = null, CancellationToken cancellationToken = default) =>
        Discovery.GetLiveAccessLogAsync(IdOrName, managementIps, cancellationToken);

    /// <summary>Starts the task now and returns.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes when NetBrain has started it.</returns>
    public virtual Task StartAsync(CancellationToken cancellationToken = default) => Discovery.StartAsync(IdOrName, cancellationToken);

    /// <summary>Starts the task, waits for the run to end and answers its results.</summary>
    /// <param name="pollInterval">How often to ask for the state; 10 seconds when <see langword="null"/>.</param>
    /// <param name="timeout">How long to wait in all; 2 hours when <see langword="null"/>.</param>
    /// <param name="cancellationToken">Cancels the wait (the run goes on on the server).</param>
    /// <returns>The results.</returns>
    /// <exception cref="NetBrainApiException">The run failed or was stopped.</exception>
    /// <exception cref="TimeoutException">The run did not end within <paramref name="timeout"/>.</exception>
    public virtual Task<IReadOnlyList<NetBrainDiscoveryResult>> RunAndWaitAsync(TimeSpan? pollInterval = null, TimeSpan? timeout = null, CancellationToken cancellationToken = default) =>
        Discovery.RunAndWaitAsync(IdOrName, pollInterval, timeout, cancellationToken);

    /// <summary>Answers the task's id or name.</summary>
    /// <returns>The id or name.</returns>
    public override string ToString() => IdOrName;
}
