// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;
using Community.NetBrain.Sites;

namespace Community.NetBrain.Http;

/// <summary>Reads a site path leniently (empty text is the empty path) and writes it as text (ADR 0009 §2).</summary>
internal sealed class SitePathConverter : JsonConverter<NetBrainSitePath>
{
    public override bool HandleNull => true;

    public override NetBrainSitePath Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        NetBrainSitePath.FromServer(LenientText.Read(ref reader));

    public override void Write(Utf8JsonWriter writer, NetBrainSitePath value, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);
        if (value.IsEmpty) writer.WriteNullValue();
        else writer.WriteStringValue(value.ToString());
    }
}
