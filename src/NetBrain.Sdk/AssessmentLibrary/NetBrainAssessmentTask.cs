// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.AssessmentLibrary;

/// <summary>An analyze, generate or uninstall task's state.</summary>
public sealed record NetBrainAssessmentTask
{
    /// <summary>Gets the task's id.</summary>
    public string TaskId { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the state, such as <see cref="NetBrainAssessmentTaskStatus.Running"/>; <see langword="default"/> when NetBrain sent none.</summary>
    public NetBrainAssessmentTaskStatus Status { get; init; }

    /// <summary>Gets whether the task has ended: any state but <see cref="NetBrainAssessmentTaskStatus.NotStart"/>, <see cref="NetBrainAssessmentTaskStatus.Running"/> and none.</summary>
    public bool IsCompleted => Status.IsCompleted;
}
