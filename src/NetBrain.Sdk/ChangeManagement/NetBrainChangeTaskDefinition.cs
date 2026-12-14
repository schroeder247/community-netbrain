// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.ChangeManagement;

/// <summary>Represents a Change Management task to create (R12.3 and later): its name, runbook template, map, change nodes and template variables.</summary>
public sealed record NetBrainChangeTaskDefinition
{
    /// <summary>Gets the task's name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the runbook template, by id or path.</summary>
    public string? RunbookTemplate { get; init; }

    /// <summary>Gets the map's path, existing or to create; <c>Public/Network Changes/{name}/{timestamp}</c> when <see langword="null"/>.</summary>
    public string? MapPath { get; init; }

    /// <summary>Gets whether an incident is created for the task; not when <see langword="null"/>.</summary>
    public bool? CreateIncident { get; init; }

    /// <summary>Gets the <c>Define Change</c> nodes; NetBrain requires at least one.</summary>
    public IReadOnlyList<NetBrainChangeNode> ChangeNodes { get; init => field = value ?? []; } = [];

    /// <summary>Gets the single template variables, for a template-based runbook template.</summary>
    public IReadOnlyList<NetBrainTemplateVariable>? SingleVariables { get; init; }

    /// <summary>Gets the table template variables, for a template-based runbook template.</summary>
    public IReadOnlyList<NetBrainTemplateTable>? TableVariables { get; init; }
}
