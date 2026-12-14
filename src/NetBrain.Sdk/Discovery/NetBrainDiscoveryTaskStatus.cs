// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Discovery;

/// <summary>Represents a discovery task's state (<c>taskStatus</c>).</summary>
public enum NetBrainDiscoveryTaskStatus
{
    /// <summary>The server does not know.</summary>
    Unknown = -1,

    /// <summary>The task has never run.</summary>
    NeverRun = 0,

    /// <summary>The task is running.</summary>
    Running = 2,

    /// <summary>The last run succeeded.</summary>
    Succeeded = 10,

    /// <summary>The last run succeeded with warnings.</summary>
    SucceededWithWarnings = 11,

    /// <summary>The last run failed.</summary>
    Failed = 20,

    /// <summary>A user stopped the last run.</summary>
    ManuallyStopped = 30,

    /// <summary>NetBrain stopped the last run.</summary>
    AutomaticallyStopped = 31,
}
