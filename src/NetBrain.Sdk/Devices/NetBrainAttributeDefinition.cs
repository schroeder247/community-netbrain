// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Devices;

/// <summary>
/// Represents a customized attribute to add to NetBrain's device schema: of devices
/// (<see cref="NetBrainDevicesClient.CreateAttributeAsync"/>), of interfaces or of modules. Set its values afterwards
/// with the area's <c>SetAttributeAsync</c>.
/// </summary>
public sealed record NetBrainAttributeDefinition
{
    /// <summary>Gets the attribute's name, as calls name it (case-sensitive).</summary>
    public required string Name { get; init; }

    /// <summary>Gets the attribute's data type.</summary>
    public required NetBrainAttributeDataType DataType { get; init; }

    /// <summary>Gets the name NetBrain's user interface shows; <see langword="null"/> shows <see cref="Name"/>.</summary>
    public string? DisplayName { get; init; }

    /// <summary>Gets the device types the attribute applies to, such as <c>Cisco Router</c>; <see langword="null"/> for all.</summary>
    public IReadOnlyList<string>? DeviceTypes { get; init; }

    /// <summary>Gets the data type of each value of a <see cref="NetBrainAttributeDataType.List"/> attribute.</summary>
    public NetBrainAttributeDataType? ItemDataType { get; init; }

    /// <summary>Gets the columns of a <see cref="NetBrainAttributeDataType.Table"/> attribute.</summary>
    public IReadOnlyList<NetBrainAttributeColumn>? Columns { get; init; }

    /// <summary>Gets whether NetBrain indexes the attribute for its full-scope search; NetBrain's pages mark it required, so it is always sent.</summary>
    public bool FullSearch { get; init; }
}
