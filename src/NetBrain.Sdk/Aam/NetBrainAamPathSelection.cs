// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Aam;

/// <summary>An application, by name, and some of its paths, by name; every path when <see cref="Paths"/> is empty.</summary>
/// <param name="Application">The application's name.</param>
public sealed record NetBrainAamPathSelection(string Application)
{
    /// <summary>Gets the paths' names; every path of the application when empty.</summary>
    public IReadOnlyList<string> Paths { get; init => field = value ?? []; } = [];
}
