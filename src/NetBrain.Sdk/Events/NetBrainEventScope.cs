// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Events;

/// <summary>Which events Event Console answers: whose they are (<c>eventType</c>).</summary>
public enum NetBrainEventScope
{
    /// <summary>No scope given; not sent.</summary>
    None = 0,

    /// <summary>The signed-in user's own events.</summary>
    Mine = 1,

    /// <summary>Events shared with the user.</summary>
    Shared = 2,

    /// <summary>Events of the whole domain; sent as 3, as the example's comment has it (the table numbers it 1; docs/upstream-defects.md, NB-API-074).</summary>
    Global = 3,
}
