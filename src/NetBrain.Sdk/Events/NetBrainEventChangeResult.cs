// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Events;

/// <summary>
/// The outcome of acknowledging, closing or deleting Event Console events: whether every event was changed, and if not,
/// NetBrain's words for which were not (status code 790210, a partial success).
/// </summary>
/// <param name="Complete">Whether every event was changed.</param>
/// <param name="Warning">NetBrain's words for what was left unchanged, when <paramref name="Complete"/> is <see langword="false"/>.</param>
public sealed record NetBrainEventChangeResult(bool Complete, string? Warning);
