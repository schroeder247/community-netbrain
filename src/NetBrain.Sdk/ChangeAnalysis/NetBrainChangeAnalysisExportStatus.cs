// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.ChangeAnalysis;

/// <summary>How far a Change Analysis export has got.</summary>
/// <param name="TaskId">The export's task id.</param>
/// <param name="FileTotal">How many files it has to process.</param>
/// <param name="FileProcessed">How many it has processed.</param>
public sealed record NetBrainChangeAnalysisExportStatus(string TaskId, int FileTotal, int FileProcessed)
{
    /// <summary>Gets whether every file is processed, so the report can be downloaded.</summary>
    public bool IsDone => FileProcessed >= FileTotal;
}
