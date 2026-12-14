// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.Http;

/// <summary>Reads a list of addresses, leaving out what doesn't parse, and writes each as text (ADR 0009 §1).</summary>
internal sealed class AddressListConverter : JsonConverter<IReadOnlyList<IPAddress>>
{
    public override bool HandleNull => true;

    public override IReadOnlyList<IPAddress> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartArray)
        {
            reader.Skip();
            return [];
        }
        List<IPAddress> addresses = [];
        while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
        {
            if (NetBrainValues.Address(LenientText.Read(ref reader)) is { } address) addresses.Add(address);
        }
        return addresses;
    }

    public override void Write(Utf8JsonWriter writer, IReadOnlyList<IPAddress> value, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);
        ArgumentNullException.ThrowIfNull(value);
        writer.WriteStartArray();
        foreach (IPAddress address in value) writer.WriteStringValue(address.ToString());
        writer.WriteEndArray();
    }
}
