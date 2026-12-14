// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.ChangeManagement;

/// <summary>Represents a column of a table variable of a template-based runbook template.</summary>
/// <param name="Name">The column's name, as the runbook template shows it.</param>
/// <param name="Type">Its type, as the template has it: <c>string</c>, <c>int</c>, <c>float</c>, <c>bool</c>, <c>device</c> or <c>interface</c>.</param>
/// <param name="Values">Its values, as strings.</param>
public sealed record NetBrainTemplateColumn(string Name, string Type, IReadOnlyList<string> Values);
