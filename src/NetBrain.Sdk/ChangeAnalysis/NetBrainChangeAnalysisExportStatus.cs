// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.ChangeAnalysis;

/// <summary>How far a Change Analysis export has got.</summary>
public sealed record NetBrainChangeAnalysisExportStatus
{
    /// <summary>Gets the export's task id.</summary>
    public string TaskId { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets how many files it has to process.</summary>
    public int FileTotal { get; init; }

    /// <summary>Gets how many it has processed.</summary>
    public int FileProcessed { get; init; }

    /// <summary>Gets whether every file is processed, so the report can be downloaded.</summary>
    public bool IsCompleted => FileProcessed >= FileTotal;
}
