// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.TriggeredAutomation;

/// <summary>A TAF task's state.</summary>
public enum NetBrainTafTaskStatus
{
    /// <summary>Waiting to run.</summary>
    Pending = 0,

    /// <summary>Running.</summary>
    Running = 1,

    /// <summary>Finished: every Network Intent has run.</summary>
    Finished = 2,

    /// <summary>Failed.</summary>
    Failed = 3,

    /// <summary>Aborted.</summary>
    Aborted = 4,
}
