// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Tenants;

/// <summary>
/// Represents automation resources to share from the working tenant with others (R10.1 and later): a runbook template,
/// Qapp, data view template or parser, or a folder of them. What is <see langword="null"/> is NetBrain's default.
/// </summary>
public sealed record NetBrainAutomationResource
{
    /// <summary>Gets the resource type. NetBrain's page lists no values; its description names runbook templates, Qapps, data view templates and parsers (docs/upstream-defects.md, NB-API-064).</summary>
    public required string Type { get; init; }

    /// <summary>Gets the resource's full path, such as <c>Shared Parsers in Tenant/system</c>; a folder includes its subfolders.</summary>
    public required string SourcePath { get; init; }

    /// <summary>Gets whether <see cref="SourcePath"/> is a folder (<see langword="true"/>) or a file; both are searched when <see langword="null"/>.</summary>
    public bool? SourceIsFolder { get; init; }

    /// <summary>Gets the shared folder to copy into; the source's own path when <see langword="null"/>.</summary>
    public string? DestinationFolder { get; init; }

    /// <summary>Gets whether resources already at the destination are overwritten; NetBrain overwrites them when <see langword="null"/>.</summary>
    public bool? Overwrite { get; init; }

    /// <summary>Gets whether the resources they use (such as a Qapp's parsers) are shared too; they are not when <see langword="null"/>.</summary>
    public bool? ImportRelatedResources { get; init; }
}
