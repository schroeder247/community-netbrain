// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Plugins;

/// <summary>A plugin run that has finished: its execution id, for its log, and how it finished.</summary>
/// <param name="ExecutionId">The run's execution id; <see cref="NetBrainPluginsClient.GetRunLogAsync"/> reads its log.</param>
/// <param name="Status">How the run finished.</param>
public sealed record NetBrainPluginRun(string ExecutionId, NetBrainPluginRunStatus Status);
