// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Benchmark;

/// <summary>Represents the Analysis Plugins a benchmark task runs at one stage (an execution point, R13).</summary>
public sealed record NetBrainBenchmarkPluginStage
{
    /// <summary>
    /// Gets the stage, as NetBrain names it, such as <c>StartBenchmarkTask</c>, <c>AfterRetrieve</c>, <c>AfterBuildTopo</c>
    /// or <c>EndBenchmarkTask</c>; each stage once per task.
    /// </summary>
    public required string ExecutionPoint { get; init; }

    /// <summary>Gets the plugins; at least one.</summary>
    public required IReadOnlyList<NetBrainBenchmarkPlugin> Plugins { get; init; }

    /// <summary>Gets whether the stage's plugins run in parallel; NetBrain runs them one after another when <see langword="null"/>.</summary>
    public bool? RunInParallel { get; init; }
}
