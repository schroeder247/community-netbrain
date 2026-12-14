// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Tenants;

/// <summary>Represents the nodes a domain uses of one licence: a module or a network technology.</summary>
public sealed record NetBrainNodeLicenseUsage
{
    /// <summary>Gets the licence, such as <c>Foundation</c> or <c>Cisco ACI</c>.</summary>
    public string Type { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the nodes used.</summary>
    public int Amount { get; init; }

    /// <summary>Gets the nodes used per device type, where NetBrain says.</summary>
    public IReadOnlyList<NetBrainDeviceTypeCount> Details { get; init => field = value ?? []; } = [];
}
