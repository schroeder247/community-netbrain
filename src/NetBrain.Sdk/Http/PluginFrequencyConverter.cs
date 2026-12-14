// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;
using Community.NetBrain.Plugins;

namespace Community.NetBrain.Http;

/// <summary>
/// Writes a plugin task's frequency as NetBrain takes it: <c>type</c> and the one matching member (<c>runOnce</c>,
/// <c>byHour</c>, <c>byDay</c>, <c>byWeek</c>, <c>byMonth</c>), times as seconds after local midnight; reads it back.
/// </summary>
internal sealed class PluginFrequencyConverter : JsonConverter<NetBrainPluginFrequency>
{
    public override NetBrainPluginFrequency? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using JsonDocument document = JsonDocument.ParseValue(ref reader);
        JsonElement root = document.RootElement;
        if (root.ValueKind != JsonValueKind.Object) return null;
        NetBrainPluginFrequencyType type = root.TryGetProperty("type", out JsonElement t) && t.TryGetInt32(out int n) ? (NetBrainPluginFrequencyType)n : NetBrainPluginFrequencyType.Once;
        string member = type switch
        {
            NetBrainPluginFrequencyType.Hourly => "byHour",
            NetBrainPluginFrequencyType.Daily => "byDay",
            NetBrainPluginFrequencyType.Weekly => "byWeek",
            NetBrainPluginFrequencyType.Monthly => "byMonth",
            _ => "runOnce",
        };
        if (!root.TryGetProperty(member, out JsonElement body) || body.ValueKind != JsonValueKind.Object) return new NetBrainPluginFrequency { Type = type };
        return new NetBrainPluginFrequency
        {
            Type = type,
            Interval = Int(body, "interval"),
            StartTime = Time(Int(body, "startTime")),
            TimeRanges = body.TryGetProperty("timeRange", out JsonElement ranges) && ranges.ValueKind == JsonValueKind.Array
                ? [.. ranges.EnumerateArray().Where(r => r.ValueKind == JsonValueKind.Object).Select(r => new NetBrainPluginTimeRange
                {
                    Start = Time(Int(r, "startTime")) ?? TimeOnly.MinValue,
                    End = Time(Int(r, "endTime")),
                })]
                : [],
            WeekDays = type == NetBrainPluginFrequencyType.Weekly && body.TryGetProperty("day", out JsonElement days) && days.ValueKind == JsonValueKind.Array
                ? [.. days.EnumerateArray().Where(d => d.ValueKind == JsonValueKind.Number).Select(d => (DayOfWeek)d.GetInt32())]
                : [],
            Months = body.TryGetProperty("month", out JsonElement months) && months.ValueKind == JsonValueKind.Array
                ? [.. months.EnumerateArray().Where(m => m.ValueKind == JsonValueKind.Number).Select(m => m.GetInt32())]
                : [],
            DayOfMonth = type == NetBrainPluginFrequencyType.Monthly ? Int(body, "day") : null,
        };
    }

    public override void Write(Utf8JsonWriter writer, NetBrainPluginFrequency value, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);
        ArgumentNullException.ThrowIfNull(value);
        writer.WriteStartObject();
        writer.WriteNumber("type", (int)value.Type);
        switch (value.Type)
        {
            case NetBrainPluginFrequencyType.Once:
                writer.WriteStartObject("runOnce");
                writer.WriteNumber("startTime", Seconds(value.StartTime ?? TimeOnly.MinValue));
                writer.WriteEndObject();
                break;
            case NetBrainPluginFrequencyType.Hourly:
                writer.WriteStartObject("byHour");
                writer.WriteNumber("interval", value.Interval ?? 1);
                writer.WriteNumber("startTime", Seconds(value.StartTime ?? TimeOnly.MinValue));
                writer.WriteEndObject();
                break;
            case NetBrainPluginFrequencyType.Daily:
                writer.WriteStartObject("byDay");
                writer.WriteNumber("interval", value.Interval ?? 1);
                Ranges(writer, value.TimeRanges);
                writer.WriteEndObject();
                break;
            case NetBrainPluginFrequencyType.Weekly:
                writer.WriteStartObject("byWeek");
                writer.WriteNumber("interval", value.Interval ?? 1);
                writer.WriteStartArray("day");
                foreach (DayOfWeek day in value.WeekDays) writer.WriteNumberValue((int)day);
                writer.WriteEndArray();
                Ranges(writer, value.TimeRanges);
                writer.WriteEndObject();
                break;
            case NetBrainPluginFrequencyType.Monthly:
                writer.WriteStartObject("byMonth");
                writer.WriteStartArray("month");
                foreach (int month in value.Months) writer.WriteNumberValue(month);
                writer.WriteEndArray();
                writer.WriteNumber("day", value.DayOfMonth ?? 1);
                Ranges(writer, value.TimeRanges);
                writer.WriteEndObject();
                break;
            default:
                throw new JsonException("NetBrain takes no plugin task frequency of type " + (int)value.Type + ".");
        }
        writer.WriteEndObject();
    }

    private static void Ranges(Utf8JsonWriter writer, IReadOnlyList<NetBrainPluginTimeRange> ranges)
    {
        writer.WriteStartArray("timeRange");
        foreach (NetBrainPluginTimeRange range in ranges)
        {
            writer.WriteStartObject();
            writer.WriteNumber("startTime", Seconds(range.Start));
            if (range.End is { } end) writer.WriteNumber("endTime", Seconds(end));
            writer.WriteEndObject();
        }
        writer.WriteEndArray();
    }

    private static int Seconds(TimeOnly time) => (int)time.ToTimeSpan().TotalSeconds;

    // Seconds after midnight, as NetBrain sends them; a value outside a day reads as no time.
    private static TimeOnly? Time(int? seconds) => seconds is >= 0 and < 86400 ? TimeOnly.FromTimeSpan(TimeSpan.FromSeconds(seconds.Value)) : null;

    private static int? Int(JsonElement element, string name) =>
        element.TryGetProperty(name, out JsonElement value) && value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out int n) ? n : null;
}
