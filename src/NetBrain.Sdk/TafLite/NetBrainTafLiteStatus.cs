// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.TafLite;

/// <summary>A TAF Lite task's state and the Network Intents it ran.</summary>
public sealed record NetBrainTafLiteStatus
{
    /// <summary>Gets the task's id.</summary>
    public string TaskId { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the task's state.</summary>
    public NetBrainTafLiteTaskStatus? Status { get; init; }

    /// <summary>Gets NetBrain's words for the state (<c>statusMessage</c>).</summary>
    public string? StatusText { get; init; }

    /// <summary>Gets the Network Intents, with their result ids once the task is finished.</summary>
    public IReadOnlyList<NetBrainTafLiteIntent> Intents { get; init => field = value ?? []; } = [];
}
