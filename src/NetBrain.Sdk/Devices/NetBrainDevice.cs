// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Net;
using System.Text.Json;
using Community.NetBrain.Sites;

namespace Community.NetBrain.Devices;

/// <summary>
/// Represents a device in NetBrain's inventory. R12 renamed the reply's fields (<c>name</c>, <c>subTypeName</c>,
/// <c>fDiscoveryTime</c> for <c>hostname</c>, <c>deviceTypeName</c>, <c>firstDiscoverTime</c>); this type reads both.
/// </summary>
public sealed record NetBrainDevice
{
    /// <summary>Gets the device id.</summary>
    public string Id { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the hostname.</summary>
    public string Hostname { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the management IP address, or <see langword="null"/> when the server sent none or not an address.</summary>
    public IPAddress? ManagementIp { get; init; }

    /// <summary>Gets the device type, such as <c>Cisco Router</c>.</summary>
    public string? DeviceType { get; init; }

    /// <summary>Gets when the device was first discovered.</summary>
    public DateTimeOffset? FirstDiscovered { get; init; }

    /// <summary>Gets when the device was last discovered.</summary>
    public DateTimeOffset? LastDiscovered { get; init; }

    /// <summary>Gets the vendor (attribute <c>vendor</c>); present when all attributes were asked for.</summary>
    public string? Vendor => Text("vendor");

    /// <summary>Gets the model (attribute <c>model</c>).</summary>
    public string? Model => Text("model");

    /// <summary>Gets the software version (attribute <c>ver</c>).</summary>
    public string? SoftwareVersion => Text("ver");

    /// <summary>Gets the serial number (attribute <c>sn</c>).</summary>
    public string? SerialNumber => Text("sn");

    /// <summary>Gets the device's site (attribute <c>site</c>); the empty path when it has none.</summary>
    public NetBrainSitePath Site => NetBrainSitePath.FromServer(Text("site"));

    /// <summary>Gets the location (attribute <c>loc</c>).</summary>
    public string? Location => Text("loc");

    /// <summary>Gets the contact (attribute <c>contact</c>).</summary>
    public string? Contact => Text("contact");

    /// <summary>Gets the description (attribute <c>descr</c>).</summary>
    public string? Description => Text("descr");

    /// <summary>Gets the asset tag (attribute <c>assetTag</c>).</summary>
    public string? AssetTag => Text("assetTag");

    /// <summary>Gets the hierarchy layer (attribute <c>layer</c>).</summary>
    public string? Layer => Text("layer");

    /// <summary>Gets every other attribute the server sent, including customized ones, by NetBrain's attribute name.</summary>
    public IReadOnlyDictionary<string, JsonElement> Attributes { get; init => field = value ?? new Dictionary<string, JsonElement>(StringComparer.OrdinalIgnoreCase); } = new Dictionary<string, JsonElement>(StringComparer.OrdinalIgnoreCase);

    /// <summary>Answers an attribute as text, or <see langword="null"/> when the server sent none.</summary>
    /// <param name="name">NetBrain's attribute name, such as <c>vendor</c> or a customized attribute's name.</param>
    /// <returns>The value as text.</returns>
    public string? GetAttribute(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        return Text(name);
    }

    private string? Text(string name) => Attributes.TryGetValue(name, out JsonElement value) ? value.ValueKind switch
    {
        JsonValueKind.String => value.GetString(),
        JsonValueKind.Null or JsonValueKind.Undefined => null,
        _ => value.GetRawText(),
    } : null;
}
