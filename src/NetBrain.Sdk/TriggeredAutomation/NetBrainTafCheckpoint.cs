// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.TriggeredAutomation;

/// <summary>A step of an AI diagnosis: what it checked and what it found.</summary>
/// <param name="Step">The step's number.</param>
/// <param name="Description">What the step checked.</param>
/// <param name="Result">What the step found.</param>
public sealed record NetBrainTafCheckpoint(int? Step, string? Description, string? Result);
