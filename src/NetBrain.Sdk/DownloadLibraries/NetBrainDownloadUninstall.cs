// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.DownloadLibraries;

/// <summary>What an uninstall started on.</summary>
/// <param name="TaskIds">The tasks being uninstalled.</param>
/// <param name="IgnoredTaskIds">Tasks named but skipped, never having been installed.</param>
public sealed record NetBrainDownloadUninstall(IReadOnlyList<string> TaskIds, IReadOnlyList<string> IgnoredTaskIds);
