// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Sites;

/// <summary>
/// Represents the dynamic search criteria of a leaf site (R11.1a and later): the devices that match are added to the
/// site when it is rebuilt (<see cref="NetBrainSiteTransaction.CommitAsync"/> with <c>rebuildSite</c>).
/// </summary>
/// <param name="Expression">How the conditions combine, naming them A, B, C, … in order, such as <c>A and (B or C)</c>.</param>
/// <param name="Conditions">The conditions.</param>
public sealed record NetBrainSiteDynamicSearch(string Expression, IReadOnlyList<NetBrainSiteSearchCondition> Conditions);
