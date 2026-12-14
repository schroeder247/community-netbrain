// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Catalog;

/// <summary>Represents one documented NetBrain endpoint and the releases that document it.</summary>
public sealed record NetBrainEndpoint
{
    /// <summary>Gets the HTTP method, such as <see cref="HttpMethod.Get"/>.</summary>
    public HttpMethod Method { get; init => field = value ?? HttpMethod.Get; } = HttpMethod.Get;

    /// <summary>Gets the path under <c>/ServicesAPI/API</c>, with NetBrain's parameter names (<c>/V1/CMDB/Discovery/Tasks/{taskId}/Run</c>).</summary>
    public string Path { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the documentation area, such as <c>Devices Management</c>.</summary>
    public string Area { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the documentation page's name, such as <c>Get Device Attributes</c>.</summary>
    public string Name { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the release families whose pinned documentation has it.</summary>
    public IReadOnlyList<NetBrainServiceVersion> ServiceVersions { get; init => field = value ?? []; } = [];

    /// <summary>Gets every documentation release that has it, such as <c>R12.1</c>.</summary>
    public IReadOnlyList<string> DocVersions { get; init => field = value ?? []; } = [];

    /// <summary>
    /// Answers whether a release of <paramref name="version"/>'s family documents this endpoint: the family's pinned
    /// documentation, or another release in its range, such as R10.0a for the 8.x family or R12.1 for R12.
    /// </summary>
    /// <param name="version">The release family.</param>
    /// <returns><see langword="true"/> when one does.</returns>
    public bool IsAvailableIn(NetBrainServiceVersion version) =>
        ServiceVersions.Contains(version) || DocVersions.Any(release => NetBrainProductVersion.FamilyOf(release) == version);
}
