// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Net;

namespace Community.NetBrain.Topology;

/// <summary>Represents the switch port an end system connects to.</summary>
public sealed record NetBrainConnectedSwitchPort
{
    /// <summary>Gets the end system's IP address, as asked.</summary>
    public required IPAddress EndSystem { get; init; }

    /// <summary>Gets the switch.</summary>
    public string Hostname { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the switch port.</summary>
    public string Interface { get; init => field = value ?? string.Empty; } = string.Empty;
}
