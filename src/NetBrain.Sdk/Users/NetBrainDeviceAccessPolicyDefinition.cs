// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Sites;

namespace Community.NetBrain.Users;

/// <summary>
/// Represents a device access policy to create or change. It covers every device unless sites are named, by id or by
/// path (not both: NetBrain would take the ids and ignore the paths).
/// </summary>
public sealed record NetBrainDeviceAccessPolicyDefinition
{
    /// <summary>Gets the policy name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets what the policy allows on its devices.</summary>
    public required IReadOnlyList<NetBrainDeviceAccessPrivilege> Privileges { get; init; }

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the ids of the sites whose devices the policy covers.</summary>
    public IReadOnlyList<string>? SiteIds { get; init; }

    /// <summary>Gets the paths of the sites whose devices the policy covers, such as <c>My Network/Boston</c>.</summary>
    public IReadOnlyList<NetBrainSitePath>? SitePaths { get; init; }
}
