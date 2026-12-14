// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Net.NetworkInformation;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.Http;

/// <summary>Reads a MAC address in any common form, and writes Cisco's dotted form, as NetBrain's pages do (ADR 0009 §1).</summary>
internal sealed class MacConverter : JsonConverter<PhysicalAddress?>
{
    public override bool HandleNull => true;

    public override PhysicalAddress? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        NetBrainValues.Mac(LenientText.Read(ref reader));

    public override void Write(Utf8JsonWriter writer, PhysicalAddress? value, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);
        if (value is null) writer.WriteNullValue();
        else writer.WriteStringValue(NetBrainValues.MacText(value));
    }
}
