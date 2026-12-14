// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.Http;

/// <summary>
/// Reads a duration NetBrain writes as a number of minutes (a number, its text, or text with units such as <c>1h 30m</c>),
/// and writes whole minutes (ADR 0009 §1); none, a negative count or unknown text is <see langword="null"/>.
/// </summary>
internal sealed class MinutesConverter : JsonConverter<TimeSpan?>
{
    public override bool HandleNull => true;

    public override TimeSpan? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Number && reader.TryGetDouble(out double count)) return Minutes(count);
        string? text = LenientText.Read(ref reader);
        return double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double parsed) ? Minutes(parsed) : NetBrainValues.Duration(text);
    }

    public override void Write(Utf8JsonWriter writer, TimeSpan? value, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);
        if (value is { } duration) writer.WriteNumberValue(NetBrainValues.WholeMinutes(duration));
        else writer.WriteNullValue();
    }

    private static TimeSpan? Minutes(double count) => count is >= 0 and < 1e10 ? TimeSpan.FromMinutes(count) : null;
}
