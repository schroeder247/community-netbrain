// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.ChangeManagement;

/// <summary>Represents a column of a table variable of a template-based runbook template.</summary>
public sealed record NetBrainTemplateColumn
{
    /// <summary>Gets the column's name, as the runbook template shows it.</summary>
    public required string Name { get; init; }

    /// <summary>Gets its type, as the template has it, such as <see cref="NetBrainTemplateColumnType.Text"/>.</summary>
    public required NetBrainTemplateColumnType Type { get; init; }

    /// <summary>Gets its values, as strings.</summary>
    public required IReadOnlyList<string> Values { get; init; }
}
