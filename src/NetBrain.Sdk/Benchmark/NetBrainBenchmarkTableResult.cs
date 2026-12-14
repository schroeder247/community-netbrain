// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Benchmark;

/// <summary>Represents how retrieving one NCT table of a device went in a benchmark run.</summary>
public sealed record NetBrainBenchmarkTableResult
{
    /// <summary>Gets the table's name.</summary>
    public string Name { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the outcome as NetBrain writes it, such as <c>Succeed</c>, <c>Failed</c> or <c>N/A</c>.</summary>
    public string? Status { get; init; }
}
