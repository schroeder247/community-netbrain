// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json.Serialization;
using Community.NetBrain.Topology;

namespace Community.NetBrain.Http.Wire;

internal sealed class ConnectedSwitchPortEnvelope : NetBrainEnvelope
{
    public string? Hostname { get; set; }

    public string? Interface { get; set; }
}

internal sealed class NeighborsEnvelope : NetBrainEnvelope
{
    public List<NeighborEntryWire>? Topology { get; set; }
}

internal sealed class NeighborEntryWire
{
    public string? Hostname { get; set; }

    public List<NeighborWire>? Neighbors { get; set; }
}

internal sealed class NeighborWire
{
    public string? Interface { get; set; }

    public string? Media { get; set; }

    public string? Topology { get; set; }

    [JsonPropertyName("connected_device")]
    public ConnectedDeviceWire? ConnectedDevice { get; set; }
}

internal sealed class ConnectedDeviceWire
{
    [JsonPropertyName("nbr_device")]
    public string? Device { get; set; }

    [JsonPropertyName("nbr_intf")]
    public string? Interface { get; set; }
}

internal sealed class OneIpEnvelope : NetBrainEnvelope
{
    [JsonPropertyName("OneIPList")]
    public List<NetBrainOneIpEntry>? Entries { get; set; }

    public OneIpPagingWire? Paging { get; set; }
}

internal sealed class OneIpPagingWire
{
    public int? Limit { get; set; }

    public bool? HasMore { get; set; }

    public string? NextAfterId { get; set; }
}
