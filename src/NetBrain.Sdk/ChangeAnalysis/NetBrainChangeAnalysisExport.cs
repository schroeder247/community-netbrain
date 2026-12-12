// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.ChangeAnalysis;

/// <summary>What a Change Analysis report covers: a time span, data types and devices.</summary>
/// <param name="Start">The report's start.</param>
/// <param name="End">The report's end.</param>
public sealed record NetBrainChangeAnalysisExport(DateTimeOffset Start, DateTimeOffset End)
{
    /// <summary>Gets the data types, such as <see cref="NetBrainChangeAnalysisDataTypes.Configuration"/>; at least one.</summary>
    public IReadOnlyList<string> DataTypes { get; init => field = value ?? []; } = [];

    /// <summary>Gets the devices' ids; every device in the domain when empty.</summary>
    public IReadOnlyList<string> DeviceIds { get; init => field = value ?? []; } = [];
}
