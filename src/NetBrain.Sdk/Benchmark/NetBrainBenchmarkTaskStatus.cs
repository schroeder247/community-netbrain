// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Benchmark;

/// <summary>Represents a benchmark task's or run's state (<c>taskStatus</c>, <c>status</c>).</summary>
public enum NetBrainBenchmarkTaskStatus
{
    /// <summary>The server does not know.</summary>
    Unknown = -1,

    /// <summary>The task has never run.</summary>
    NeverRun = 0,

    /// <summary>The task is running.</summary>
    Running = 2,

    /// <summary>The run succeeded.</summary>
    Succeeded = 10,

    /// <summary>The run succeeded with warnings.</summary>
    SucceededWithWarnings = 11,

    /// <summary>The run failed.</summary>
    Failed = 20,

    /// <summary>A user stopped the run.</summary>
    ManuallyStopped = 30,

    /// <summary>NetBrain stopped the run, at its time limit or another system setting.</summary>
    AutomaticallyStopped = 31,
}
