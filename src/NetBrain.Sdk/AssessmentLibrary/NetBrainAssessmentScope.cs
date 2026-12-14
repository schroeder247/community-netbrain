// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.AssessmentLibrary;

/// <summary>Where an assessment asset's relevant devices come from.</summary>
public sealed record NetBrainAssessmentScope
{
    /// <summary>Gets where they come from, such as <see cref="NetBrainAssessmentScopeType.AllNetwork"/>; <see langword="default"/> when NetBrain sent none.</summary>
    public NetBrainAssessmentScopeType Type { get; init; }

    /// <summary>Gets the feature definition's or reference cluster's id, if any.</summary>
    public string? Id { get; init; }
}
