// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;
using Community.NetBrain.TafLite;

namespace Community.NetBrain.Http.Wire;

internal sealed record TafLiteRunRequest(string Endpoint, string PassKey, IReadOnlyList<string> FilterDevices, IReadOnlyList<string> IntentColumns, TafLiteRunOption Option);

internal sealed record TafLiteRunOption(
    bool? RawData,
    int? DataSource,
    IReadOnlyDictionary<string, string>? RowFilter,
    [property: JsonPropertyName("maxExecuteNIColumn")] int? MaxExecuteNIColumn);

internal sealed class TafLiteTaskEnvelope : NetBrainEnvelope
{
    /// <summary>The table writes <c>taskID</c>, the example <c>taskId</c>; names are read case-insensitively.</summary>
    public string? TaskId { get; set; }
}

internal sealed record TafLiteStatusRequest(string Endpoint, string TaskId);

internal sealed class TafLiteStatusEnvelope : NetBrainEnvelope
{
    public string? TaskId { get; set; }

    /// <summary>A string in the table, a number in the examples (docs/upstream-defects.md, NB-API-078).</summary>
    public int? Status { get; set; }

    public string? StatusMessage { get; set; }

    public List<NetBrainTafLiteIntent>? Intents { get; set; }

    public NetBrainTafLiteStatus ToStatus(string taskId) => new()
    {
        TaskId = TaskId ?? taskId,
        Status = (NetBrainTafLiteTaskStatus?)Status,
        StatusText = StatusMessage,
        Intents = Intents ?? [],
    };
}

internal sealed record IntentResultRequest(string Endpoint, string NiResultId, IReadOnlyList<int> Output);

internal sealed record LatestIntentResultRequest(string NiIdOrPath, string? StartTime, string? EndTime, IReadOnlyList<int> Output);

internal sealed class IntentResultWire
{
    public string? NiId { get; set; }

    public string? NiName { get; set; }

    public string? NiResultId { get; set; }

    public string? TimePoint { get; set; }

    public List<JsonElement>? StatusCodes { get; set; }

    public List<NetBrainIntentCsv>? Csvs { get; set; }

    public List<IntentRawDataWire>? RawDatas { get; set; }

    public List<IntentMapWire>? Maps { get; set; }

    public string? DownloadTicketId { get; set; }

    /// <summary>Each result in the examples carries the envelope's fields; they are not the result's.</summary>
    public JsonElement? StatusCode { get; set; }

    public string? StatusDescription { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? Rest { get; set; }

    public NetBrainIntentResult ToResult() => new()
    {
        IntentId = NiId,
        IntentName = NiName,
        ResultId = NiResultId,
        TimePoint = NetBrainValues.Moment(TimePoint),
        StatusCodes = [.. (StatusCodes ?? []).Select(c => c.ValueKind == JsonValueKind.String ? c.GetString() ?? string.Empty : c.GetRawText())],
        Csvs = Csvs ?? [],
        RawData = [.. (RawDatas ?? []).Select(r => new NetBrainIntentRawData { DeviceName = r.DeviceName ?? r.Device, Command = r.Command, RawData = r.RawData })],
        Maps = [.. (Maps ?? []).Select(m => new NetBrainIntentMap
        {
            Id = m.Id,
            Name = m.Name,
            Url = Uri.TryCreate(m.Url, UriKind.RelativeOrAbsolute, out Uri? url) && m.Url!.Length > 0 ? url : null,
            Type = NetBrainIntentMapType.TryParse(m.Type, out NetBrainIntentMapType type) ? type : default,
        })],
        DownloadTicketId = string.IsNullOrEmpty(DownloadTicketId) ? null : DownloadTicketId,
        Extra = Rest,
    };
}

internal sealed class IntentRawDataWire
{
    public string? DeviceName { get; set; }

    /// <summary>One example's spelling of <c>deviceName</c> (docs/upstream-defects.md, NB-API-078).</summary>
    public string? Device { get; set; }

    public string? Command { get; set; }

    public string? RawData { get; set; }
}

internal sealed class IntentMapWire
{
    public string? Id { get; set; }

    public string? Name { get; set; }

    public string? Url { get; set; }

    public string? Type { get; set; }
}

internal sealed record AdtDataRequest(string Endpoint, string PassKey, IReadOnlyList<string>? FilterDevices, IReadOnlyList<string>? Columns, AdtDataOption Option);

internal sealed record AdtDataOption(bool? AutoRefresh, IReadOnlyDictionary<string, string>? RowFilter, int? PageSize, int? PageNumber);

internal sealed class AdtDataEnvelope : NetBrainEnvelope
{
    public string? AdtName { get; set; }

    public List<NetBrainAdtColumn>? Columns { get; set; }

    public List<List<JsonElement>>? Rows { get; set; }

    public string? Summary { get; set; }

    public NetBrainAdtData ToData() => new()
    {
        AdtName = AdtName,
        Columns = Columns ?? [],
        Rows = [.. (Rows ?? []).Select(r => (IReadOnlyList<JsonElement>)r)],
        Summary = Summary,
        Extra = Rest,
    };
}
