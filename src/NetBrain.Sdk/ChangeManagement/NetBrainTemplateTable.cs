// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.ChangeManagement;

/// <summary>Represents a table variable of a template-based runbook template.</summary>
public sealed record NetBrainTemplateTable
{
    /// <summary>Gets the table variable's name.</summary>
    public required string TableName { get; init; }

    /// <summary>Gets its columns.</summary>
    public required IReadOnlyList<NetBrainTemplateColumn> Columns { get; init; }
}
