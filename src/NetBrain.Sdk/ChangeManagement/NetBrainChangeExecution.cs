// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.ChangeManagement;

/// <summary>Represents a Change Management execution's state, node by node (R12.3 and later).</summary>
public sealed record NetBrainChangeExecution
{
    /// <summary>Gets the execution's id.</summary>
    public string TaskId { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the execution's state.</summary>
    public NetBrainChangeExecutionStatus Status { get; init; }

    /// <summary>Gets each node's state and outcome.</summary>
    public IReadOnlyList<NetBrainChangeNodeExecution> Nodes { get; init => field = value ?? []; } = [];
}
