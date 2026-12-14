// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Adt;

/// <summary>What updating ADT rows did (<c>result</c>).</summary>
public enum NetBrainAdtUpdateOutcome
{
    /// <summary>Matching rows were updated (<c>Update</c>).</summary>
    Updated,

    /// <summary>No row matched, and none was inserted (<c>NotMatched</c>).</summary>
    NotMatched,

    /// <summary>No row matched, so one was inserted (<c>Insert</c>).</summary>
    Inserted,
}
