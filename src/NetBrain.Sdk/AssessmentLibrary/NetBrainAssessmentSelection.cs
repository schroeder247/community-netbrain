// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.AssessmentLibrary;

/// <summary>Which assessment assets a call works on: library versions and assessment features (AF); an asset must match both when both are given, and every eligible asset when neither is.</summary>
public sealed record NetBrainAssessmentSelection
{
    /// <summary>Gets the library versions, such as <c>2.0</c>, matched exactly.</summary>
    public IReadOnlyList<string> LibraryVersions { get; init => field = value ?? []; } = [];

    /// <summary>Gets the AFs' ids, each with all its ARs.</summary>
    public IReadOnlyList<string> AfIds { get; init => field = value ?? []; } = [];
}
