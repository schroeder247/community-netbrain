// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.Http;

/// <summary>Reads a network such as <c>10.1.1.0/24</c> leniently, and writes it as text (ADR 0009 §1).</summary>
internal sealed class NetworkConverter : JsonConverter<IPNetwork?>
{
    public override bool HandleNull => true;

    public override IPNetwork? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        NetBrainValues.Network(LenientText.Read(ref reader));

    public override void Write(Utf8JsonWriter writer, IPNetwork? value, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);
        if (value is { } network) writer.WriteStringValue(network.ToString());
        else writer.WriteNullValue();
    }
}
