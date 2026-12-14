// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Events;

/// <summary>What to do to Event Console events (<c>eventStatus</c>): acknowledge them, close them, or both.</summary>
[Flags]
public enum NetBrainEventChange
{
    /// <summary>Nothing; not accepted.</summary>
    None = 0,

    /// <summary>Acknowledge the events.</summary>
    Acknowledge = 1,

    /// <summary>Close the events.</summary>
    Close = 2,
}
