// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.ChangeAnalysis;

/// <summary>What a Change Analysis report covers: a time span, data types and devices.</summary>
public sealed record NetBrainChangeAnalysisExport
{
    /// <summary>Gets the report's start.</summary>
    public required DateTimeOffset Start { get; init; }

    /// <summary>Gets the report's end.</summary>
    public required DateTimeOffset End { get; init; }

    /// <summary>Gets the data types, such as <see cref="NetBrainChangeAnalysisDataTypes.Configuration"/>; at least one.</summary>
    public IReadOnlyList<string> DataTypes { get; init => field = value ?? []; } = [];

    /// <summary>Gets the devices' ids; every device in the domain when empty.</summary>
    public IReadOnlyList<string> DeviceIds { get; init => field = value ?? []; } = [];
}
