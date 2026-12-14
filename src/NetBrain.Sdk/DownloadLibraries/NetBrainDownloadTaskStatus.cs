// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.DownloadLibraries;

/// <summary>A NetBrain Download task's install state in the domain.</summary>
public enum NetBrainDownloadTaskStatus
{
    /// <summary>Never installed in the domain.</summary>
    None = 0,

    /// <summary>Being installed.</summary>
    Installing = 1,

    /// <summary>Installed.</summary>
    Installed = 2,

    /// <summary>The last install failed.</summary>
    InstallFailed = 3,

    /// <summary>Uninstalled.</summary>
    Uninstalled = 4,

    /// <summary>Waiting to be installed.</summary>
    WaitingInstall = 5,
}
