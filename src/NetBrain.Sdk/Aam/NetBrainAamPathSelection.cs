// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Aam;

/// <summary>An application, by name, and some of its paths, by name; every path when <see cref="Paths"/> is empty.</summary>
public sealed record NetBrainAamPathSelection
{
    /// <summary>Gets the application's name.</summary>
    public required string Application { get; init; }

    /// <summary>Gets the paths' names; every path of the application when empty.</summary>
    public IReadOnlyList<string> Paths { get; init => field = value ?? []; } = [];
}
