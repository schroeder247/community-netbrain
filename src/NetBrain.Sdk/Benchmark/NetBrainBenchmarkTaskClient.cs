// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Benchmark;

/// <summary>
/// One benchmark task, named by its name: what <see cref="NetBrainBenchmarkClient"/>'s indexer answers, without a call
/// (ADR 0009 §6). Each method is the benchmark client's method for this task. NetBrain has no call that reads a task's
/// definition, so a handle has no <c>GetAsync</c>.
/// </summary>
/// <example>
/// <code>
/// NetBrainBenchmarkTaskClient nightly = netbrain.Benchmark["Nightly"];
/// NetBrainBenchmarkRun run = await nightly.RunAndWaitAsync();
/// </code>
/// </example>
public class NetBrainBenchmarkTaskClient
{
    private readonly NetBrainBenchmarkClient? _benchmark;

    /// <summary>Initializes a handle for a mock, which overrides the members it uses.</summary>
    protected NetBrainBenchmarkTaskClient()
    {
        Name = string.Empty;
    }

    internal NetBrainBenchmarkTaskClient(NetBrainBenchmarkClient benchmark, string name)
    {
        _benchmark = benchmark;
        Name = name;
    }

    /// <summary>Gets the task's name.</summary>
    public virtual string Name { get; }

    private NetBrainBenchmarkClient Benchmark =>
        _benchmark ?? throw new InvalidOperationException("This handle was made for a mock; override the members the test uses.");

    /// <summary>Deletes the task's definition; a run in progress goes on.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes when NetBrain has deleted it.</returns>
    public virtual Task DeleteAsync(CancellationToken cancellationToken = default) => Benchmark.DeleteAsync(Name, cancellationToken);

    /// <summary>Starts the task now and returns.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes when NetBrain has started it.</returns>
    /// <exception cref="NetBrainApiException">The task is already running (794005), or does not exist.</exception>
    public virtual Task StartAsync(CancellationToken cancellationToken = default) => Benchmark.StartAsync(Name, cancellationToken);

    /// <summary>Answers the task's state.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The state.</returns>
    public virtual Task<NetBrainBenchmarkTaskStatus> GetStatusAsync(CancellationToken cancellationToken = default) => Benchmark.GetStatusAsync(Name, cancellationToken);

    /// <summary>Answers the task's runs, scheduled and on demand.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The runs, as NetBrain orders them.</returns>
    public virtual Task<IReadOnlyList<NetBrainBenchmarkRun>> GetRunsAsync(CancellationToken cancellationToken = default) => Benchmark.GetRunsAsync(Name, cancellationToken);

    /// <summary>Starts the task, waits for the run to end and answers it.</summary>
    /// <param name="pollInterval">How often to ask for the state; 10 seconds when <see langword="null"/>.</param>
    /// <param name="timeout">How long to wait in all; 4 hours when <see langword="null"/>.</param>
    /// <param name="cancellationToken">Cancels the wait (the run goes on on the server).</param>
    /// <returns>The run.</returns>
    /// <exception cref="NetBrainApiException">The run failed or was stopped.</exception>
    /// <exception cref="TimeoutException">The run did not end within <paramref name="timeout"/>.</exception>
    public virtual Task<NetBrainBenchmarkRun> RunAndWaitAsync(TimeSpan? pollInterval = null, TimeSpan? timeout = null, CancellationToken cancellationToken = default) =>
        Benchmark.RunAndWaitAsync(Name, pollInterval, timeout, cancellationToken);

    /// <summary>Answers the task's name.</summary>
    /// <returns>The name.</returns>
    public override string ToString() => Name;
}
