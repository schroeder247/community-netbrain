// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;
using Community.NetBrain.Topology;

namespace Community.NetBrain.Http;

/// <summary>Reads a One-IP source as its text, any text kept and none read as <see langword="default"/>, and writes the text (ADR 0009 §3).</summary>
internal sealed class OneIpSourceConverter : JsonConverter<NetBrainOneIpSource>
{
    public override bool HandleNull => true;

    public override NetBrainOneIpSource Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        NetBrainOneIpSource.TryParse(LenientText.Read(ref reader), out NetBrainOneIpSource value) ? value : default;

    public override void Write(Utf8JsonWriter writer, NetBrainOneIpSource value, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);
        if (value == default) writer.WriteNullValue();
        else writer.WriteStringValue(value.ToString());
    }
}
