// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Devices;

/// <summary>Represents one column of a table-type customized attribute.</summary>
/// <param name="Name">The column's name, shown as its header.</param>
/// <param name="DataType">The column's data type.</param>
public sealed record NetBrainAttributeColumn(string Name, NetBrainAttributeDataType DataType)
{
    /// <summary>Gets the column's display name; <see langword="null"/> for none.</summary>
    public string? DisplayName { get; init; }

    /// <summary>Gets whether NetBrain compares the table's rows by this column.</summary>
    public bool IsKey { get; init; }
}
