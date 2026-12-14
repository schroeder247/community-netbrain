// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.TriggeredAutomation;

/// <summary>Whether a Network Intent ran as the primary diagnosis or a follow-up.</summary>
public enum NetBrainTafDiagnosisType
{
    /// <summary>The primary diagnosis.</summary>
    Primary = 0,

    /// <summary>A follow-up triggered diagnosis.</summary>
    FollowUp = 1,
}
