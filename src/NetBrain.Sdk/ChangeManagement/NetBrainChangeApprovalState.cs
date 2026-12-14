// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.ChangeManagement;

/// <summary>Names the approval state a ticketing system gives a Change Management runbook, by the number NetBrain takes.</summary>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1027:Mark enums with FlagsAttribute", Justification = "NetBrain's state numbers, one per state; 4 is unused and they do not combine.")]
public enum NetBrainChangeApprovalState
{
    /// <summary>Being planned.</summary>
    Planning = 0,

    /// <summary>Waiting for approval.</summary>
    Pending = 1,

    /// <summary>Approved.</summary>
    Approved = 2,

    /// <summary>Rejected.</summary>
    Rejected = 3,

    /// <summary>Archived.</summary>
    Archived = 5,
}
