// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.AssessmentLibrary;

/// <summary>An analyze, generate or uninstall task's state.</summary>
/// <param name="TaskId">The task's id.</param>
/// <param name="Status">The state, as NetBrain names it: <c>NotStart</c>, <c>Running</c>, <c>Completed</c>, <c>CompletedWithWarning</c>, <c>CompletedWithError</c>, <c>Crashed</c> or <c>Cancelled</c>.</param>
public sealed record NetBrainAssessmentTask(string TaskId, string? Status)
{
    /// <summary>Gets whether the task has ended: any state but <c>NotStart</c> and <c>Running</c>.</summary>
    public bool IsEnded => Status is not ("NotStart" or "Running" or null);
}
