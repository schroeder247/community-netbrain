// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Plugins;

/// <summary>The plugins a scheduled task runs.</summary>
public sealed record NetBrainPluginGroup
{
    /// <summary>Gets whether they run in parallel (NetBrain's default: no).</summary>
    public bool? IsParallel { get; init; }

    /// <summary>Gets the plugins.</summary>
    public IReadOnlyList<NetBrainScheduledPlugin> Plugins { get; init => field = value ?? []; } = [];
}
