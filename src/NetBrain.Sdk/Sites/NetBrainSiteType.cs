// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Sites;

/// <summary>Classifies a site in NetBrain's site tree (<c>siteType</c> in replies, <c>siteCategory</c> in a properties update).</summary>
public enum NetBrainSiteType
{
    /// <summary>The built-in root site, <c>My Network</c>; NetBrain refuses to change it.</summary>
    Root = 0,

    /// <summary>A container (parent) site, which holds other sites.</summary>
    Container = 1,

    /// <summary>A leaf site, which holds devices.</summary>
    Leaf = 2,
}
