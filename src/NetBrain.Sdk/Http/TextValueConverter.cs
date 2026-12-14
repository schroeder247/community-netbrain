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
/// Reads an extensible enum (ADR 0009 §3) as its text, any text kept and none read as <see langword="default"/>, and writes
/// the text; <see langword="default"/> is written as <see langword="null"/>.
/// </summary>
/// <typeparam name="T">The extensible enum, whose parse refuses empty text.</typeparam>
internal sealed class TextValueConverter<T> : JsonConverter<T>
    where T : struct, IParsable<T>, IEquatable<T>
{
    public override bool HandleNull => true;

    public override T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        T.TryParse(LenientText.Read(ref reader), CultureInfo.InvariantCulture, out T value) ? value : default;

    public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);
        if (value.Equals(default)) writer.WriteNullValue();
        else writer.WriteStringValue(value.ToString());
    }
}
