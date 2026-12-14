// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.ChangeManagement;

/// <summary>Represents how a runbook node fared in a Change Management execution: its state, and whether its changes and rollbacks succeeded.</summary>
public sealed record NetBrainChangeNodeExecution
{
    /// <summary>Gets the node's name.</summary>
    public string NodeName { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the node's state.</summary>
    public NetBrainChangeNodeStatus? Status { get; init; }

    /// <summary>Gets whether the node executed.</summary>
    public bool? Executed { get; init; }

    /// <summary>Gets whether its changes succeeded.</summary>
    public bool? ChangesSucceeded { get; init; }

    /// <summary>Gets whether its changes failed.</summary>
    public bool? ChangesFailed { get; init; }

    /// <summary>Gets whether its rollbacks succeeded.</summary>
    public bool? RollbacksSucceeded { get; init; }

    /// <summary>Gets whether its rollbacks failed.</summary>
    public bool? RollbacksFailed { get; init; }
}
