// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Benchmark;

/// <summary>Represents the Analysis Plugins a benchmark task runs at one stage (an execution point, R13).</summary>
/// <param name="ExecutionPoint">
/// The stage, as NetBrain names it, such as <c>StartBenchmarkTask</c>, <c>AfterRetrieve</c>, <c>AfterBuildTopo</c> or
/// <c>EndBenchmarkTask</c>; each stage once per task.
/// </param>
/// <param name="Plugins">The plugins; at least one.</param>
public sealed record NetBrainBenchmarkPluginStage(string ExecutionPoint, IReadOnlyList<NetBrainBenchmarkPlugin> Plugins)
{
    /// <summary>Gets whether the stage's plugins run in parallel; NetBrain runs them one after another when <see langword="null"/>.</summary>
    public bool? RunInParallel { get; init; }
}
