// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Events;

/// <summary>The kind of task an Event Console event came from (<c>taskType</c>).</summary>
public enum NetBrainEventTaskType
{
    /// <summary>No kind given.</summary>
    None = 0,

    /// <summary>A Qapp run.</summary>
    RunQapp = 1,

    /// <summary>An instant Qapp.</summary>
    InstantQapp = 2,

    /// <summary>A 7×24 monitor task.</summary>
    Monitor = 3,

    /// <summary>A dashboard.</summary>
    Dashboard = 4,

    /// <summary>A scheduled task.</summary>
    ScheduledTask = 5,

    /// <summary>The Qapp scheduler, running a Qapp.</summary>
    QappSchedulerQapp = 6,

    /// <summary>The Qapp scheduler, calculating a path.</summary>
    QappSchedulerPath = 7,

    /// <summary>Verified by hand.</summary>
    ManuallyVerified = 8,

    /// <summary>Verified by a benchmark.</summary>
    BenchmarkVerified = 9,

    /// <summary>Verified by a runbook.</summary>
    RunbookVerified = 10,

    /// <summary>Verified by an API-triggered diagnosis.</summary>
    ApiTriggeredDiagnosisVerified = 11,
}
