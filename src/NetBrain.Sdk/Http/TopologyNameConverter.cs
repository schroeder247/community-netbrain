// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;
using Community.NetBrain.Topology;

namespace Community.NetBrain.Http;

/// <summary>Reads a topology name as its text, any text kept and none read as <see langword="default"/>, and writes the text (ADR 0009 §3).</summary>
internal sealed class TopologyNameConverter : JsonConverter<NetBrainTopologyName>
{
    public override bool HandleNull => true;

    public override NetBrainTopologyName Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        NetBrainTopologyName.TryParse(LenientText.Read(ref reader), out NetBrainTopologyName value) ? value : default;

    public override void Write(Utf8JsonWriter writer, NetBrainTopologyName value, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);
        if (value == default) writer.WriteNullValue();
        else writer.WriteStringValue(value.ToString());
    }
}
