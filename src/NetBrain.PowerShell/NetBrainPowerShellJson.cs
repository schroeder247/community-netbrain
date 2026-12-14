// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Globalization;
using System.Management.Automation;
using System.Text.Json;

namespace Community.NetBrain.PowerShell;

/// <summary>Turns JSON from NetBrain into what PowerShell shows and pipes: objects with properties, arrays, numbers, text.</summary>
internal static class NetBrainPowerShellJson
{
    // Walked by hand rather than through ConvertFrom-Json: the SDK already holds the parsed JsonElement, and the cmdlet
    // would have to write it back to text for PowerShell to parse it again.
    public static object? ToPowerShell(JsonElement value) => value.ValueKind switch
    {
        JsonValueKind.Object => Object(value),
        JsonValueKind.Array => value.EnumerateArray().Select(ToPowerShell).ToArray(),
        JsonValueKind.String => value.GetString(),
        JsonValueKind.Number => value.TryGetInt64(out long whole) ? (object)whole : value.GetDouble(),
        JsonValueKind.True => true,
        JsonValueKind.False => false,
        _ => null,
    };

    public static PSObject Object(IEnumerable<KeyValuePair<string, JsonElement>> properties, params IReadOnlyList<KeyValuePair<string, object?>> first)
    {
        PSObject result = new();
        foreach (KeyValuePair<string, object?> property in first) result.Properties.Add(new PSNoteProperty(property.Key, property.Value));
        foreach (KeyValuePair<string, JsonElement> property in properties) result.Properties.Add(new PSNoteProperty(property.Key, ToPowerShell(property.Value)));
        return result;
    }

    private static PSObject Object(JsonElement value) =>
        Object(value.EnumerateObject().Select(p => new KeyValuePair<string, JsonElement>(p.Name, p.Value)));

    /// <summary>Reads a hashtable, an object or JSON text as one JSON object; throws <see cref="PSArgumentException"/> naming <paramref name="parameter"/> when it is not one.</summary>
    public static JsonElement ToJsonObject(object? value, string parameter)
    {
        string json = value switch
        {
            string text => text,
            PSObject { BaseObject: string text } => text,
            var other => ToJson(other),
        };
        JsonElement element;
        try
        {
            using JsonDocument document = JsonDocument.Parse(json);
            element = document.RootElement.Clone();
        }
        catch (JsonException e)
        {
            throw new PSArgumentException("-" + parameter + " is not JSON: " + e.Message, e);
        }
        return element.ValueKind == JsonValueKind.Object ? element : throw new PSArgumentException("-" + parameter + " must be one object, not " + element.ValueKind + ".");
    }

    /// <summary>Writes a PowerShell value (a hashtable, an object, an array) as JSON text for a request body.</summary>
    public static string ToJson(object? value)
    {
        using MemoryStream buffer = new();
        using (Utf8JsonWriter writer = new(buffer))
        {
            Write(writer, value);
        }
        return System.Text.Encoding.UTF8.GetString(buffer.ToArray());
    }

    private static void Write(Utf8JsonWriter writer, object? value)
    {
        object? raw = value is PSObject wrapped && wrapped.BaseObject is not PSCustomObject ? wrapped.BaseObject : value;
        switch (raw)
        {
            case null:
                writer.WriteNullValue();
                break;
            case string text:
                writer.WriteStringValue(text);
                break;
            case bool flag:
                writer.WriteBooleanValue(flag);
                break;
            case int or long or short or sbyte or byte or ushort or uint:
                writer.WriteNumberValue(Convert.ToInt64(raw, CultureInfo.InvariantCulture));
                break;
            case ulong large:
                writer.WriteNumberValue(large);
                break;
            case double or float or decimal:
                writer.WriteNumberValue(Convert.ToDouble(raw, CultureInfo.InvariantCulture));
                break;
            // ISO 8601, with the offset the value carries: PowerShell turns JSON's date strings into these, and they must
            // go back as dates, not in this machine's culture.
            case DateTime moment:
                writer.WriteStringValue(moment);
                break;
            case DateTimeOffset moment:
                writer.WriteStringValue(moment);
                break;
            case System.Collections.IDictionary map:
                writer.WriteStartObject();
                foreach (System.Collections.DictionaryEntry entry in map)
                {
                    writer.WritePropertyName(Convert.ToString(entry.Key, CultureInfo.InvariantCulture) ?? string.Empty);
                    Write(writer, entry.Value);
                }
                writer.WriteEndObject();
                break;
            case PSObject custom:
                writer.WriteStartObject();
                foreach (PSPropertyInfo property in custom.Properties)
                {
                    writer.WritePropertyName(property.Name);
                    Write(writer, property.Value);
                }
                writer.WriteEndObject();
                break;
            case System.Collections.IEnumerable items:
                writer.WriteStartArray();
                foreach (object? item in items) Write(writer, item);
                writer.WriteEndArray();
                break;
            case IFormattable formattable:
                writer.WriteStringValue(formattable.ToString(null, CultureInfo.InvariantCulture));
                break;
            default:
                writer.WriteStringValue(value!.ToString());
                break;
        }
    }
}
