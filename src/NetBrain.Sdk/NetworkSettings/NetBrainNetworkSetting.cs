// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Net;
using System.Text.Json;

namespace Community.NetBrain.NetworkSettings;

/// <summary>
/// Represents a network setting as NetBrain lists it, its common fields named and the rest of its kind's fields in
/// <see cref="AdditionalProperties"/> as NetBrain sent them. NetBrain answers secret fields empty in its examples;
/// whatever it sends is kept there, and never printed.
/// </summary>
public sealed record NetBrainNetworkSetting
{
    /// <summary>Gets the setting's kind.</summary>
    public NetBrainNetworkSettingKind Kind { get; init; }

    /// <summary>Gets the alias, which names the setting.</summary>
    public string Alias { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets NetBrain's id for the setting (Get All Network Settings).</summary>
    public string? Id { get; init; }

    /// <summary>Gets the user name, where the kind has one.</summary>
    public string? UserName { get; init; }

    /// <summary>Gets how many devices use the setting (<c>deviceCount</c>, or <c>refCount</c> in Get All).</summary>
    public int? DeviceCount { get; init; }

    /// <summary>Gets how the login authenticates (Telnet/SSH logins); a number NetBrain adds later reads as its value.</summary>
    /// <remarks>NetBrain lists 0 for a password and 2 for an SSH public key (R12/Network Setting/Get Network Settings API.md:62).</remarks>
    public NetBrainCliLoginMode? CliMode { get; init; }

    /// <summary>Gets the SNMP version, as NetBrain numbers it (SNMP credentials).</summary>
    public int? SnmpVersion { get; init; }

    /// <summary>Gets the SSH key's name, where the kind has one.</summary>
    public string? KeyName { get; init; }

    /// <summary>Gets the IP address (jump boxes), or <see langword="null"/> when the server sent none or not an address.</summary>
    public IPAddress? IpAddress { get; init; }

    /// <summary>Gets the port, where the kind has one.</summary>
    public int? Port { get; init; }

    /// <summary>Gets the setting's other fields, as NetBrain sent them.</summary>
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties { get; init => field = value ?? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty; } = System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty;

    /// <summary>Answers the kind and alias, never a field's value.</summary>
    /// <returns>The setting's name for messages.</returns>
    public override string ToString() => Kind + " " + Alias;
}
