// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Paths;

/// <summary>
/// Represents which path NetBrain 7.x and 8.x calculate (<c>pathAnalysisSet</c>), in the Calculate Path body that takes
/// the gateway as <c>sourceGwIP</c>, <c>sourceGwDev</c> and <c>sourceGwIntf</c>. Later bodies have no such field; the
/// L3 active path is <see cref="NetBrainPathOptions.L3ActivePath"/> there.
/// </summary>
public enum NetBrainPathType
{
    /// <summary>No path type; not a value NetBrain accepts.</summary>
    None = 0,

    /// <summary>The layer 3 path.</summary>
    L3 = 1,

    /// <summary>The layer 2 path.</summary>
    L2 = 2,

    /// <summary>The layer 3 active path.</summary>
    L3Active = 3,
}
