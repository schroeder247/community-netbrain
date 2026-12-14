// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;
using Community.NetBrain.Interfaces;

namespace Community.NetBrain.Http;

/// <summary>Reads an interface's address and prefix, such as <c>10.8.3.2/30</c>, leniently, and writes it as text (ADR 0009 §2).</summary>
internal sealed class InterfaceAddressConverter : JsonConverter<NetBrainInterfaceAddress?>
{
    public override bool HandleNull => true;

    public override NetBrainInterfaceAddress? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        NetBrainInterfaceAddress.TryParse(LenientText.Read(ref reader)?.Trim(), out NetBrainInterfaceAddress address) ? address : null;

    public override void Write(Utf8JsonWriter writer, NetBrainInterfaceAddress? value, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);
        if (value is { } address) writer.WriteStringValue(address.ToString());
        else writer.WriteNullValue();
    }
}
