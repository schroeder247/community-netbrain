// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Users;

/// <summary>
/// Represents a device access policy to create or change. It covers every device unless sites are named, by id or by
/// path (not both: NetBrain would take the ids and ignore the paths).
/// </summary>
/// <param name="Name">The policy name.</param>
/// <param name="Privileges">What the policy allows on its devices.</param>
public sealed record NetBrainDeviceAccessPolicyDefinition(string Name, IReadOnlyList<NetBrainDeviceAccessPrivilege> Privileges)
{
    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the ids of the sites whose devices the policy covers.</summary>
    public IReadOnlyList<string>? SiteIds { get; init; }

    /// <summary>Gets the paths of the sites whose devices the policy covers, such as <c>My Network/Boston</c>.</summary>
    public IReadOnlyList<string>? SitePaths { get; init; }
}
