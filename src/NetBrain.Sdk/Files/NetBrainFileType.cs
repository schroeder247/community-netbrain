// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Files;

/// <summary>The kind of an item in NetBrain's file tree.</summary>
public enum NetBrainFileType
{
    /// <summary>A folder.</summary>
    Folder = 0,

    /// <summary>A map.</summary>
    Map = 11,

    /// <summary>A dashboard.</summary>
    Dashboard = 21,

    /// <summary>A file uploaded from Windows, such as a script or a document.</summary>
    WindowsFile = 999,
}
