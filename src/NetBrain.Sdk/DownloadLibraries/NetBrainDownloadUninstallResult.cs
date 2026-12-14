// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.DownloadLibraries;

/// <summary>What an uninstall started on.</summary>
public sealed record NetBrainDownloadUninstallResult
{
    /// <summary>Gets the tasks being uninstalled.</summary>
    public IReadOnlyList<string> TaskIds { get; init => field = value ?? []; } = [];

    /// <summary>Gets tasks named but skipped, never having been installed.</summary>
    public IReadOnlyList<string> IgnoredTaskIds { get; init => field = value ?? []; } = [];
}
