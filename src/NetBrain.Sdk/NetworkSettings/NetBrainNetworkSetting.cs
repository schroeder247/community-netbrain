// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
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

    /// <summary>Gets the login's authentication mode, as NetBrain numbers it (Telnet/SSH logins).</summary>
    public int? CliMode { get; init; }

    /// <summary>Gets the SNMP version, as NetBrain numbers it (SNMP credentials).</summary>
    public int? SnmpVersion { get; init; }

    /// <summary>Gets the SSH key's name, where the kind has one.</summary>
    public string? KeyName { get; init; }

    /// <summary>Gets the IP address (jump boxes).</summary>
    public string? IpAddress { get; init; }

    /// <summary>Gets the port, where the kind has one.</summary>
    public int? Port { get; init; }

    /// <summary>Gets the setting's other fields, as NetBrain sent them.</summary>
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties { get; init => field = value ?? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty; } = System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty;

    /// <summary>Answers the kind and alias, never a field's value.</summary>
    /// <returns>The setting's name for messages.</returns>
    public override string ToString() => Kind + " " + Alias;
}
