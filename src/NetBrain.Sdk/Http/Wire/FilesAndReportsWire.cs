// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;
using Community.NetBrain.AuditLogs;
using Community.NetBrain.Files;

namespace Community.NetBrain.Http.Wire;

internal sealed record FileListRequest(string FolderId, IReadOnlyList<int> FileTypes);

/// <summary>Get Folder ID's and Get Files by Folder Path's body: <c>folderpath</c>, lowercase p, as the table and examples write it.</summary>
internal sealed record FolderPathRequest([property: JsonPropertyName("folderpath")] string FolderPath);

internal sealed class FileItemsEnvelope : NetBrainEnvelope
{
    public List<NetBrainFileItem>? Items { get; set; }
}

internal sealed class FolderIdEnvelope : NetBrainEnvelope
{
    public string? FolderId { get; set; }
}

internal sealed record ChangeAnalysisExportRequest(
    string StartDate,
    string EndDate,
    IReadOnlyList<string> DataTypeList,
    [property: JsonPropertyName("deviceIDList")] IReadOnlyList<string> DeviceIdList);

internal sealed class ChangeAnalysisTaskEnvelope : NetBrainEnvelope
{
    /// <summary>The table and sample code write <c>taskID</c>; names are read case-insensitively.</summary>
    public string? TaskId { get; set; }
}

internal sealed class ChangeAnalysisStatusEnvelope : NetBrainEnvelope
{
    public int? FileTotal { get; set; }

    public int? FileProcessed { get; set; }
}

internal sealed class AuditLogsEnvelope : NetBrainEnvelope
{
    public List<AuditLogWire>? AuditLogs { get; set; }
}

internal sealed class AuditLogWire
{
    public string? Time { get; set; }

    /// <summary>What tells one entry from the next, to notice a page answered twice; entries have no id.</summary>
    [JsonIgnore]
    public string Key => string.Join('\u001f', Time, UserName?.GetRawText(), TenantName, DomainName, MachineName);

    /// <summary>The table types it as an integer, the examples answer text (docs/upstream-defects.md, NB-API-079).</summary>
    public JsonElement? UserName { get; set; }

    public string? TenantName { get; set; }

    public string? DomainName { get; set; }

    public string? MachineName { get; set; }

    public string? IpAddress { get; set; }

    public string? UserAgent { get; set; }

    public string? Module { get; set; }

    public string? Message { get; set; }

    public int? Status { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? Rest { get; set; }

    public NetBrainAuditLog ToLog() => new()
    {
        Time = NetBrainValues.Moment(Time),
        UserName = UserName switch
        {
            { ValueKind: JsonValueKind.String } s => s.GetString(),
            { ValueKind: JsonValueKind.Number } n => n.GetRawText(),
            _ => null,
        },
        TenantName = Text(TenantName),
        DomainName = Text(DomainName),
        MachineName = Text(MachineName),
        IpAddress = NetBrainValues.Address(IpAddress),
        UserAgent = UserAgent,
        Module = Module,
        Message = Message,
        Status = Status,
        Extra = Rest,
    };

    private static string? Text(string? value) => string.IsNullOrEmpty(value) ? null : value;
}

internal sealed class SearchEnvelope : NetBrainEnvelope
{
    public SearchResultWire? SearchResult { get; set; }

    // The last record scanned, which the request's index describes but the reply's table does not name.
    public int? Index { get; set; }
}

internal sealed class SearchResultWire
{
    public List<SearchDeviceWire>? Devices { get; set; }
}

internal sealed class SearchDeviceWire
{
    public string? DeviceName { get; set; }
}
