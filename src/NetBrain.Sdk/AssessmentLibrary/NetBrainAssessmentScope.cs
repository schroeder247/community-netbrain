// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.AssessmentLibrary;

/// <summary>Where an assessment asset's relevant devices come from.</summary>
/// <param name="Type"><c>AllNetwork</c>, <c>FeatureDefinition</c> or <c>ReferenceCluster</c>.</param>
/// <param name="Id">The feature definition's or reference cluster's id, if any.</param>
public sealed record NetBrainAssessmentScope(string? Type, string? Id);
