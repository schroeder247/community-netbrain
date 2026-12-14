// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.ChangeManagement;

/// <summary>
/// Represents what a <c>Define Change</c> node of a Change Management task changes: the devices, and the change and
/// rollback scripts, given whole or by template name.
/// </summary>
public sealed record NetBrainChangeNode
{
    /// <summary>Gets the devices; NetBrain refuses a task without any.</summary>
    public IReadOnlyList<string> Devices { get; init => field = value ?? []; } = [];

    /// <summary>Gets the node's name; the runbook's first <c>Define Change</c> node when <see langword="null"/>.</summary>
    public string? NodeName { get; init; }

    /// <summary>Gets the change script.</summary>
    public string? Configlet { get; init; }

    /// <summary>Gets the change script's template name, used when <see cref="Configlet"/> is empty.</summary>
    public string? ConfigletTemplate { get; init; }

    /// <summary>Gets the rollback script.</summary>
    public string? Rollback { get; init; }

    /// <summary>Gets the rollback script's template name, used when <see cref="Rollback"/> is empty.</summary>
    public string? RollbackTemplate { get; init; }
}
