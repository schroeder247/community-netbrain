// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Sites;

/// <summary>
/// Represents the dynamic search criteria of a leaf site (R11.1a and later): the devices that match are added to the
/// site when it is rebuilt (<see cref="NetBrainSiteTransaction.CommitAsync"/> with <c>rebuildSite</c>).
/// </summary>
public sealed record NetBrainSiteDynamicSearch
{
    /// <summary>Gets how the conditions combine, naming them A, B, C, … in order, such as <c>A and (B or C)</c>.</summary>
    public required string Expression { get; init; }

    /// <summary>Gets the conditions.</summary>
    public required IReadOnlyList<NetBrainSiteSearchCondition> Conditions { get; init; }
}
