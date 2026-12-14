// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Devices;

/// <summary>Represents one column of a table-type customized attribute.</summary>
public sealed record NetBrainAttributeColumn
{
    /// <summary>Gets the column's name, shown as its header.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the column's data type.</summary>
    public required NetBrainAttributeDataType DataType { get; init; }

    /// <summary>Gets the column's display name; <see langword="null"/> for none.</summary>
    public string? DisplayName { get; init; }

    /// <summary>Gets whether NetBrain compares the table's rows by this column.</summary>
    public bool IsKey { get; init; }
}
