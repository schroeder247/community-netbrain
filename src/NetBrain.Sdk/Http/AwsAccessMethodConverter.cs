// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;
using Community.NetBrain.ApiServers;

namespace Community.NetBrain.Http;

/// <summary>Reads an AWS access method as its text, any text kept and none read as <see langword="default"/>, and writes the text (ADR 0009 §3).</summary>
internal sealed class AwsAccessMethodConverter : JsonConverter<NetBrainAwsAccessMethod>
{
    public override bool HandleNull => true;

    public override NetBrainAwsAccessMethod Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        NetBrainAwsAccessMethod.TryParse(LenientText.Read(ref reader), out NetBrainAwsAccessMethod method) ? method : default;

    public override void Write(Utf8JsonWriter writer, NetBrainAwsAccessMethod value, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);
        if (value == default) writer.WriteNullValue();
        else writer.WriteStringValue(value.ToString());
    }
}
