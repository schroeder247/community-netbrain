// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.DeviceTuning;

/// <summary>Represents a tune task's state, as NetBrain numbers it.</summary>
public enum NetBrainTuneTaskStatus
{
    /// <summary>The task is not valid, or NetBrain does not know it.</summary>
    Invalid = -1,

    /// <summary>The task has started.</summary>
    Started = 0,

    /// <summary>The task is running.</summary>
    Running = 1,

    /// <summary>The task is stopping.</summary>
    Stopping = 2,

    /// <summary>The task has stopped: its results are complete.</summary>
    Stopped = 3,
}
