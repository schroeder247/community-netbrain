// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Topology;

/// <summary>Represents a topology build task's state (<c>status</c>: <c>running</c> or 1, <c>finished</c> or 2).</summary>
public enum NetBrainTopologyBuildStatus
{
    /// <summary>A state this SDK does not know.</summary>
    Unknown = 0,

    /// <summary>The build is running.</summary>
    Running = 1,

    /// <summary>The build has finished.</summary>
    Finished = 2,
}
