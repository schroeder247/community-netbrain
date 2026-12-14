// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Http;

namespace Community.NetBrain.Benchmark;

/// <summary>
/// The benchmark calls of R13: R10.1's, and a task also takes the built-in live data it retrieves
/// (<see cref="NetBrainBenchmarkTaskDefinition.RetrieveData"/>) and the Analysis Plugins it runs
/// (<see cref="NetBrainBenchmarkTaskDefinition.PluginStages"/>).
/// </summary>
public class NetBrainR13BenchmarkClient : NetBrainR11BenchmarkClient
{
    /// <summary>Initializes a client for a mock, which overrides the members it uses.</summary>
    protected NetBrainR13BenchmarkClient()
    {
    }

    internal NetBrainR13BenchmarkClient(NetBrainTransport transport)
        : base(transport)
    {
    }

    /// <inheritdoc/>
    public override Task CreateAsync(NetBrainBenchmarkTaskDefinition task, CancellationToken cancellationToken = default) =>
        SendCreateAsync(task, withR13Fields: true, cancellationToken);

    /// <inheritdoc/>
    public override Task UpdateAsync(NetBrainBenchmarkTaskDefinition task, string? newName = null, CancellationToken cancellationToken = default) =>
        SendUpdateAsync(task, newName, withR13Fields: true, cancellationToken);
}
