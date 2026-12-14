// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Events;

/// <summary>
/// The outcome of acknowledging, closing or deleting Event Console events: whether every event was changed, and if not,
/// NetBrain's words for which were not (status code 790210, a partial success).
/// </summary>
public sealed record NetBrainEventChangeResult
{
    /// <summary>Gets whether every event was changed.</summary>
    public bool Complete { get; init; }

    /// <summary>Gets NetBrain's words for what was left unchanged, when <see cref="Complete"/> is <see langword="false"/>.</summary>
    public string? Warning { get; init; }
}
