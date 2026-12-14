// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.TriggeredAutomation;

/// <summary>A Network Intent's status code message: alerts only, when it raised any.</summary>
public sealed record NetBrainTafMessage
{
    /// <summary>Gets the message's kind.</summary>
    public NetBrainTafMessageType? Type { get; init; }

    /// <summary>Gets the message.</summary>
    public string? Message { get; init; }
}
