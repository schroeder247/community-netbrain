// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.AssessmentLibrary;

/// <summary>How to generate golden assets; NetBrain's default for any option left <see langword="null"/>.</summary>
public sealed record NetBrainAssessmentGenerate
{
    /// <summary>Gets which assets; every eligible asset when <see langword="null"/>.</summary>
    public NetBrainAssessmentSelection? Selection { get; init; }

    /// <summary>Gets whether to generate only assets with relevant devices (NetBrain's default: yes).</summary>
    public bool? RequireRelevantDevice { get; init; }

    /// <summary>Gets whether to verify the golden configuration afterwards (default: yes).</summary>
    public bool? VerifyGoldenConfig { get; init; }

    /// <summary>Gets whether to run the member intents afterwards (default: yes).</summary>
    public bool? RunMemberIntent { get; init; }

    /// <summary>Gets whether to import AI insights (default: yes).</summary>
    public bool? ImportAIInsight { get; init; }

    /// <summary>Gets whether to overwrite assets changed locally (default: no).</summary>
    public bool? OverwriteLocalModified { get; init; }
}
