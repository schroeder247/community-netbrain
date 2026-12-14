// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json.Serialization;
using Community.NetBrain.Aam;

namespace Community.NetBrain.Http.Wire;

internal sealed record AamApplicationRequest(string? Id, string Name, string? Description, IReadOnlyList<AamDeviceRequest> RelatedDevices, bool? Overwrite);

internal sealed record AamDeviceRequest(string DeviceName, int? Weight);

internal sealed record AamAddPathsRequest(string ApplicationId, IReadOnlyList<NetBrainAamPathDefinition> Paths, bool Overwrite);

/// <summary>Update Application Path's body: the path's fields with its id.</summary>
internal sealed record AamPathUpdateRequest(
    string Id,
    string Name,
    string Source,
    [property: JsonPropertyName("dest")] string Destination,
    [property: JsonConverter(typeof(TextOrNumberConverter))] string? SourcePort,
    [property: JsonPropertyName("destPort"), JsonConverter(typeof(TextOrNumberConverter))] string? DestinationPort,
    [property: JsonPropertyName("protocolKeyWord")] string? ProtocolKeyword,
    NetBrainAamRoutingScheme? RoutingScheme,
    string? Group,
    [property: JsonPropertyName("isLiveUseBaseLineConfig")] bool? LiveUsesBaselineConfig,
    [property: JsonPropertyName("advancedOption")] NetBrainAamPathOptions? Options);

internal sealed record AamBatchAddRequest(IReadOnlyList<AamBatchApplication> ApplicationPaths, bool Overwrite);

internal sealed record AamBatchApplication(string Name, IReadOnlyList<NetBrainAamPathDefinition> Paths);

internal sealed record AamSelection(string Application, IReadOnlyList<string>? Paths);

internal sealed class AamApplicationEnvelope : NetBrainEnvelope
{
    public string? Id { get; set; }

    public string? Name { get; set; }

    public string? Description { get; set; }

    public List<NetBrainAamDevice>? RelatedDevices { get; set; }

    public NetBrainAamApplication ToApplication() => new() { Id = Id, Name = Name, Description = Description, RelatedDevices = RelatedDevices ?? [], Extra = Rest };
}

/// <summary>Add Path's reply: <c>paths</c> in the examples, <c>path</c> in the table (docs/upstream-defects.md, NB-API-081).</summary>
internal sealed class AamPathsEnvelope : NetBrainEnvelope
{
    public List<NetBrainAamPath>? Paths { get; set; }

    public NetBrainAamPath? Path { get; set; }
}

internal sealed class AamDataEnvelope<T> : NetBrainEnvelope
{
    public List<T>? Data { get; set; }
}

internal sealed class AamSelectionWire
{
    public string? Application { get; set; }

    public List<string>? Paths { get; set; }
}
