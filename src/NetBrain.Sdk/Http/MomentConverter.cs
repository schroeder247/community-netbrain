// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.Http;

/// <summary>
/// Reads a moment in any form NetBrain's pages document, text or a Unix time, and writes ISO 8601 in UTC, with <c>Z</c> (ADR 0009 §1).
/// </summary>
internal sealed class MomentConverter : JsonConverter<DateTimeOffset?>
{
    public override bool HandleNull => true;

    public override DateTimeOffset? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        reader.TokenType == JsonTokenType.Number && reader.TryGetInt64(out long unix) ? NetBrainValues.Moment(unix)
        : NetBrainValues.Moment(LenientText.Read(ref reader));

    public override void Write(Utf8JsonWriter writer, DateTimeOffset? value, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);
        // The same instant in UTC, written with Z as NetBrain's pages write it.
        if (value is { } moment) writer.WriteStringValue(moment.UtcDateTime);
        else writer.WriteNullValue();
    }
}
