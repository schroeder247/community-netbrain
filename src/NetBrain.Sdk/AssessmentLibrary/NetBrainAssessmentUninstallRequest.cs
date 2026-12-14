// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.AssessmentLibrary;

/// <summary>Which installed assessment assets to uninstall: local versions or library versions (not both), and/or assessment features; at least one, so nothing is removed by accident.</summary>
public sealed record NetBrainAssessmentUninstallRequest
{
    /// <summary>Gets the installed (local) versions.</summary>
    public IReadOnlyList<string> LocalVersions { get; init => field = value ?? []; } = [];

    /// <summary>Gets the library versions.</summary>
    public IReadOnlyList<string> LibraryVersions { get; init => field = value ?? []; } = [];

    /// <summary>Gets the AFs' ids, all their versions.</summary>
    public IReadOnlyList<string> AfIds { get; init => field = value ?? []; } = [];
}
