// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Http;

namespace Community.NetBrain.Benchmark;

/// <summary>
/// The benchmark calls of the 8.x family (7.1 to R10.0a): a change sends the whole task, since the 8.x pages mark the
/// start date, the schedule and the scope required on Update Benchmark Task, where R10.1 and later keep what is left out.
/// </summary>
public class NetBrainV8BenchmarkClient : NetBrainBenchmarkClient
{
    /// <summary>Initializes a client for a mock, which overrides the members it uses.</summary>
    protected NetBrainV8BenchmarkClient()
    {
    }

    internal NetBrainV8BenchmarkClient(NetBrainTransport transport)
        : base(transport)
    {
    }

    /// <inheritdoc/>
    /// <exception cref="ArgumentException">The task leaves out its start date, schedule or scope, which 8.x requires.</exception>
    public override Task UpdateAsync(NetBrainBenchmarkTaskDefinition task, string? newName = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(task);
        if (task.StartDate is null || task.Schedule is null || task.Scope is null)
            throw new ArgumentException("NetBrain 8.x changes a benchmark task only with its StartDate, Schedule and Scope.", nameof(task));
        return base.UpdateAsync(task, newName, cancellationToken);
    }
}
