// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.DownloadLibraries;

/// <summary>What is running on a NetBrain Download library.</summary>
public enum NetBrainDownloadActivity
{
    /// <summary>Nothing: read each task's result.</summary>
    Idle = 0,

    /// <summary>An install is running.</summary>
    Installing = 1,

    /// <summary>An uninstall is running.</summary>
    Uninstalling = 2,
}
