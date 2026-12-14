// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Adt;

/// <summary>What updating ADT rows did, and to how many rows.</summary>
public sealed record NetBrainAdtRowUpdate
{
    /// <summary>Gets what it did, or <see langword="null"/> for a word NetBrain's page does not list.</summary>
    public NetBrainAdtUpdateOutcome? Outcome { get; init; }

    /// <summary>Gets how many rows it updated or inserted.</summary>
    public int Count { get; init; }
}
