// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.ChangeManagement;

/// <summary>Represents a Change Management task execution's state, as NetBrain numbers it.</summary>
public enum NetBrainChangeExecutionStatus
{
    /// <summary>Waiting to run.</summary>
    Waiting = 0,

    /// <summary>Running.</summary>
    Running = 1,

    /// <summary>Stopped before it finished.</summary>
    Stopped = 2,

    /// <summary>Finished.</summary>
    Finished = 3,
}
