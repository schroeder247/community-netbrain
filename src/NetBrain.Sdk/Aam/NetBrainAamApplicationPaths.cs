// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Aam;

/// <summary>Paths to add to an application, by the application's name (Add Multiple Application Paths in Batches).</summary>
public sealed record NetBrainAamApplicationPaths
{
    /// <summary>Gets the application's name.</summary>
    public required string ApplicationName { get; init; }

    /// <summary>Gets the paths.</summary>
    public IReadOnlyList<NetBrainAamPathDefinition> Paths { get; init => field = value ?? []; } = [];
}
