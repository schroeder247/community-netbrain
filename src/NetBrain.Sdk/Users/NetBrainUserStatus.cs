// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Users;

/// <summary>Represents the state of a user account (<c>status</c>).</summary>
public enum NetBrainUserStatus
{
    /// <summary>The server sent no state (8.x servers do not).</summary>
    Unknown = 0,

    /// <summary>The account is active.</summary>
    Active = 1,

    /// <summary>The account is inactive.</summary>
    Inactive = 2,

    /// <summary>The account is pending.</summary>
    Pending = 3,

    /// <summary>The account was deactivated.</summary>
    Deactivated = 4,

    /// <summary>The account is unavailable.</summary>
    Unavailable = 5,
}
