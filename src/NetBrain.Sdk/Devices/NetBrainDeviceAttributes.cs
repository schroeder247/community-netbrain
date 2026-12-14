// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;

namespace Community.NetBrain.Devices;

/// <summary>
/// Represents a device's attributes by NetBrain's attribute name (<c>GET /V1/CMDB/Devices/Attributes</c>): the record is
/// the dictionary of its <see cref="Attributes"/>, names compared ignoring case.
/// </summary>
public sealed record NetBrainDeviceAttributes : IReadOnlyDictionary<string, JsonElement>
{
    /// <summary>Gets the device.</summary>
    public string Hostname { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the attributes; values keep their JSON type.</summary>
    public IReadOnlyDictionary<string, JsonElement> Attributes { get; init => field = value ?? new Dictionary<string, JsonElement>(StringComparer.OrdinalIgnoreCase); } = new Dictionary<string, JsonElement>(StringComparer.OrdinalIgnoreCase);

    /// <summary>Gets how many attributes the device has.</summary>
    public int Count => Attributes.Count;

    /// <summary>Gets the attributes' names.</summary>
    public IEnumerable<string> Keys => Attributes.Keys;

    /// <summary>Gets the attributes' values.</summary>
    public IEnumerable<JsonElement> Values => Attributes.Values;

    /// <summary>Gets an attribute's value by name.</summary>
    /// <param name="key">The attribute's name.</param>
    /// <returns>Its value.</returns>
    /// <exception cref="KeyNotFoundException">The device has no such attribute.</exception>
    public JsonElement this[string key] => Attributes[key];

    /// <summary>Answers whether the device has an attribute.</summary>
    /// <param name="key">The attribute's name.</param>
    /// <returns>Whether it has it.</returns>
    public bool ContainsKey(string key) => Attributes.ContainsKey(key);

    /// <summary>Reads an attribute's value, if the device has it.</summary>
    /// <param name="key">The attribute's name.</param>
    /// <param name="value">Its value, when it has it.</param>
    /// <returns>Whether it has it.</returns>
    public bool TryGetValue(string key, out JsonElement value) => Attributes.TryGetValue(key, out value);

    /// <summary>Enumerates the attributes.</summary>
    /// <returns>The enumerator.</returns>
    public IEnumerator<KeyValuePair<string, JsonElement>> GetEnumerator() => Attributes.GetEnumerator();

    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
}
