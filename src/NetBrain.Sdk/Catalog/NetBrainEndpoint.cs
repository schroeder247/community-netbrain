// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Catalog;

/// <summary>Represents one documented NetBrain endpoint and the releases that document it.</summary>
/// <param name="Method">The HTTP method.</param>
/// <param name="Path">The path under <c>/ServicesAPI/API</c>, with NetBrain's parameter names (<c>/V1/CMDB/Discovery/Tasks/{taskId}/Run</c>).</param>
/// <param name="Area">The documentation area, such as <c>Devices Management</c>.</param>
/// <param name="Name">The documentation page's name, such as <c>Get Device Attributes</c>.</param>
/// <param name="ServiceVersions">The release families whose pinned documentation has it.</param>
/// <param name="DocVersions">Every documentation release that has it, such as <c>R12.1</c>.</param>
public sealed record NetBrainEndpoint(
    string Method,
    string Path,
    string Area,
    string Name,
    IReadOnlyList<NetBrainServiceVersion> ServiceVersions,
    IReadOnlyList<string> DocVersions)
{
    /// <summary>Answers whether <paramref name="version"/>'s documentation has this endpoint.</summary>
    /// <param name="version">The release family.</param>
    /// <returns><see langword="true"/> when it does.</returns>
    public bool IsAvailableIn(NetBrainServiceVersion version) => ServiceVersions.Contains(version);
}
