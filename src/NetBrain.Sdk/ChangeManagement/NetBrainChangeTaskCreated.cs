// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.ChangeManagement;

/// <summary>Represents a Change Management task just created: its runbook's id and URL.</summary>
public sealed record NetBrainChangeTaskCreated
{
    /// <summary>Gets the runbook's id, which names the task to the other calls.</summary>
    public string RunbookId { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the runbook's URL in NetBrain.</summary>
    public Uri? RunbookUrl { get; init; }
}
