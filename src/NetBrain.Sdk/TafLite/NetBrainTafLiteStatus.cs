// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.TafLite;

/// <summary>A TAF Lite task's state and the Network Intents it ran.</summary>
/// <param name="TaskId">The task's id.</param>
/// <param name="Status">The task's state.</param>
/// <param name="StatusText">NetBrain's words for the state (<c>statusMessage</c>).</param>
/// <param name="Intents">The Network Intents, with their result ids once the task is finished.</param>
public sealed record NetBrainTafLiteStatus(string TaskId, NetBrainTafLiteTaskStatus? Status, string? StatusText, IReadOnlyList<NetBrainTafLiteIntent> Intents);
