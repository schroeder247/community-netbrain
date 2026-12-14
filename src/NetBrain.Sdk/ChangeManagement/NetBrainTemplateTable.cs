// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.ChangeManagement;

/// <summary>Represents a table variable of a template-based runbook template.</summary>
/// <param name="TableName">The table variable's name.</param>
/// <param name="Columns">Its columns.</param>
public sealed record NetBrainTemplateTable(string TableName, IReadOnlyList<NetBrainTemplateColumn> Columns);
