// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;
using Community.NetBrain.Devices;

namespace Community.NetBrain.Http.Wire;

internal sealed record AttributeColumnWire(string Name, string? DisplayName, string DataType, bool IsKey);

/// <summary>
/// A customized attribute as Create Devices, Interface and Module Attribute take it. Where a table's columns go is the
/// one difference between pages: <c>columns</c> on the device page of R10.1 to R12.1, <c>subDataType</c> everywhere else.
/// </summary>
internal sealed record AttributeDefinitionRequest(
    string? InterfaceType,
    string AttributeName,
    string? AttributeDisplayName,
    // Written as null when absent: the interface and module pages mark it required and say null applies to every type.
    [property: JsonIgnore(Condition = JsonIgnoreCondition.Never)] IReadOnlyList<string>? DeviceTypeNames,
    string DataType,
    JsonElement? SubDataType,
    IReadOnlyList<AttributeColumnWire>? Columns,
    bool IsFullSearch)
{
    public static AttributeDefinitionRequest From(NetBrainAttributeDefinition definition, bool columnsInSubDataType, string? interfaceType = null)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentException.ThrowIfNullOrWhiteSpace(definition.Name, nameof(definition));
        if (definition.DataType == NetBrainAttributeDataType.List && definition.ItemDataType is null)
            throw new ArgumentException("A list attribute needs its ItemDataType.", nameof(definition));
        if (definition.DataType == NetBrainAttributeDataType.Table && definition.Columns is not { Count: > 0 })
            throw new ArgumentException("A table attribute needs at least one column.", nameof(definition));
        if (definition.DataType == NetBrainAttributeDataType.Table && definition.Columns!.Any(static c => string.IsNullOrWhiteSpace(c?.Name)))
            throw new ArgumentException("Name every column of a table attribute.", nameof(definition));
        IReadOnlyList<AttributeColumnWire>? columns = definition.DataType == NetBrainAttributeDataType.Table
            ? [.. definition.Columns!.Select(c => new AttributeColumnWire(c.Name, c.DisplayName, Name(c.DataType), c.IsKey))]
            : null;
        JsonElement? subDataType = definition.DataType switch
        {
            NetBrainAttributeDataType.List => JsonSerializer.SerializeToElement(Name(definition.ItemDataType!.Value), DeviceDataJsonContext.Default.String),
            NetBrainAttributeDataType.Table when columnsInSubDataType => JsonSerializer.SerializeToElement(columns!, DeviceDataJsonContext.Default.IReadOnlyListAttributeColumnWire),
            _ => null,
        };
        return new(interfaceType, definition.Name, definition.DisplayName, definition.DeviceTypes, Name(definition.DataType), subDataType,
            columnsInSubDataType ? null : columns, definition.FullSearch);
    }

    /// <summary>Answers NetBrain's name of a data type.</summary>
    public static string Name(NetBrainAttributeDataType type) => type switch
    {
        NetBrainAttributeDataType.Text => "string",
        NetBrainAttributeDataType.Number => "double",
        NetBrainAttributeDataType.WholeNumber => "int",
        NetBrainAttributeDataType.Boolean => "bool",
        NetBrainAttributeDataType.List => "list",
        NetBrainAttributeDataType.Table => "table",
        NetBrainAttributeDataType.Time => "time",
        NetBrainAttributeDataType.MacAddress => "mac",
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Not an attribute data type."),
    };
}

internal sealed class DeviceRawDataEnvelope : NetBrainEnvelope
{
    public string? Content { get; set; }

    public string? RetrievalTime { get; set; }
}

internal sealed class DeviceTableDataEnvelope : NetBrainEnvelope
{
    public List<JsonElement>? Columns { get; set; }

    public List<List<JsonElement>>? Rows { get; set; }

    public bool? IsAllLoaded { get; set; }
}

internal sealed class FrontServerEnvelope : NetBrainEnvelope
{
    public string? Alias { get; set; }

    public string? IpOrHostname { get; set; }
}
