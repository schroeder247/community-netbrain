// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;

namespace Community.NetBrain.Modules;

/// <summary>Represents a module of a device, such as a line card, with its attributes (<c>GET /V1/CMDB/Modules/Attributes</c>).</summary>
public sealed record NetBrainDeviceModule
{
    /// <summary>Gets the device.</summary>
    public string Hostname { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the module's full name, such as <c>slot1</c>.</summary>
    public string Name { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets every attribute the server sent, including customized ones, by NetBrain's attribute name.</summary>
    public IReadOnlyDictionary<string, JsonElement> Attributes { get; init => field = value ?? new Dictionary<string, JsonElement>(StringComparer.OrdinalIgnoreCase); } = new Dictionary<string, JsonElement>(StringComparer.OrdinalIgnoreCase);

    /// <summary>Gets the module type (attribute <c>type</c>).</summary>
    public string? Type => Text("type");

    /// <summary>Gets the ports (attribute <c>ports</c>).</summary>
    public string? Ports => Text("ports");

    /// <summary>Gets the serial number (attribute <c>sn</c>).</summary>
    public string? SerialNumber => Text("sn");

    /// <summary>Gets the hardware revision (attribute <c>hwrev</c>).</summary>
    public string? HardwareRevision => Text("hwrev");

    /// <summary>Gets the firmware revision (attribute <c>fwrev</c>).</summary>
    public string? FirmwareRevision => Text("fwrev");

    /// <summary>Gets the software revision (attribute <c>swrev</c>).</summary>
    public string? SoftwareRevision => Text("swrev");

    /// <summary>Gets the description (attribute <c>descr</c>).</summary>
    public string? Description => Text("descr");

    /// <summary>Answers an attribute as text, or <see langword="null"/> when the server sent none.</summary>
    /// <param name="name">NetBrain's attribute name, such as <c>sn</c> or a customized attribute's name.</param>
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
