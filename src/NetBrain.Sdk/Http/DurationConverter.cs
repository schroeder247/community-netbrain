// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.Http;

/// <summary>
/// Reads a duration in any form NetBrain's pages document (<c>9h 40m 34s</c>, <c>00:00:00</c>, a number of seconds), and
/// writes whole seconds (ADR 0009 §1).
/// </summary>
internal sealed class DurationConverter : JsonConverter<TimeSpan?>
{
    public override bool HandleNull => true;

    public override TimeSpan? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        reader.TokenType == JsonTokenType.Number && reader.TryGetDouble(out double seconds) ? NetBrainValues.Seconds(seconds)
        : NetBrainValues.Duration(LenientText.Read(ref reader));

    public override void Write(Utf8JsonWriter writer, TimeSpan? value, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);
        if (value is { } duration) writer.WriteNumberValue(NetBrainValues.WholeSeconds(duration));
        else writer.WriteNullValue();
    }
}
