// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Plugins;

/// <summary>A plugin run's state; a run is finished from <see cref="CompletedNormally"/> on.</summary>
public enum NetBrainPluginRunStatus
{
    /// <summary>No record yet: not started, or an unknown id.</summary>
    NoJob = -1,

    /// <summary>Submitted (what starting a run answers).</summary>
    NoStart = 0,

    /// <summary>Running.</summary>
    Executing = 3,

    /// <summary>Finished, and <c>run(input)</c> answered true.</summary>
    CompletedNormally = 4,

    /// <summary>Failed: the path was not found, <c>run(input)</c> raised, or answered false or nothing; read its log.</summary>
    CompletedWithError = 5,

    /// <summary>Crashed.</summary>
    CompletedWithCrash = 6,

    /// <summary>Stopped.</summary>
    Canceled = 7,

    /// <summary>Succeeded with a warning.</summary>
    CompletedWithWarning = 8,
}
