// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.ChangeManagement;

/// <summary>Represents a single variable of a template-based runbook template, by its exact name in the template.</summary>
/// <param name="Name">The variable's name, as the runbook template shows it.</param>
/// <param name="Values">Its values.</param>
public sealed record NetBrainTemplateVariable(string Name, IReadOnlyList<string> Values);
