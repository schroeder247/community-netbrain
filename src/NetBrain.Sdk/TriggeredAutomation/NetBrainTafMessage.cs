// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.TriggeredAutomation;

/// <summary>A Network Intent's status code message: alerts only, when it raised any.</summary>
/// <param name="Type">The message's kind.</param>
/// <param name="Message">The message.</param>
public sealed record NetBrainTafMessage(NetBrainTafMessageType? Type, string? Message);
