// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.TriggeredAutomation;

/// <summary>A step of an AI diagnosis: what it checked and what it found.</summary>
public sealed record NetBrainTafCheckpoint
{
    /// <summary>Gets the step's number.</summary>
    public int? Step { get; init; }

    /// <summary>Gets what the step checked.</summary>
    public string? Description { get; init; }

    /// <summary>Gets what the step found.</summary>
    public string? Result { get; init; }
}
