// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.Users;

/// <summary>
/// Represents an external authentication server and what NetBrain takes from it (<c>businessObj</c>). The connect
/// password is a secret: it is sent, never printed (<see cref="ToString"/> leaves it out), and NetBrain does not send
/// it back.
/// </summary>
public sealed record NetBrainExternalServer
{
    /// <summary>Gets the server's address, such as <c>ldap.example.com/dc=example,dc=com</c>.</summary>
    public string Address { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the organizational unit the user groups are in, such as <c>ou=Groups</c> (<c>group_root</c>).</summary>
    [JsonPropertyName("group_root")]
    public string? GroupRoot { get; init; }

    /// <summary>Gets the organizational unit the user accounts are in (<c>user_root</c>).</summary>
    [JsonPropertyName("user_root")]
    public string? UserRoot { get; init; }

    /// <summary>Gets how NetBrain connects to the server.</summary>
    public NetBrainExternalConnectType ConnectType { get; init; }

    /// <summary>Gets the server's port, such as 389.</summary>
    public int? Port { get; init; }

    /// <summary>Gets the account NetBrain connects as; NetBrain advises the domain/user form for AD, and the manager for an LDAP server with more than 500 groups.</summary>
    public string? ConnectName { get; init; }

    /// <summary>Gets the password of <see cref="ConnectName"/>; a secret (<c>connectPwd</c>).</summary>
    [JsonPropertyName("connectPwd")]
    public string? ConnectPassword { get; init; }

    /// <summary>Gets the server's user groups NetBrain admits, with the roles each one's members get.</summary>
    public IReadOnlyList<NetBrainExternalGroup>? Groups { get; init; }

    /// <summary>Gets which server attribute fills each account field.</summary>
    public IReadOnlyList<NetBrainExternalAttributeMapping>? AttributeMappings { get; init; }

    /// <summary>Gets the advanced settings, as NetBrain writes them.</summary>
    public JsonElement? AdvancedSettings { get; init; }

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them; sent back when saved.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }

    // The compiler's ToString calls this in place of its own, which would print the connect password.
    [System.Diagnostics.CodeAnalysis.SuppressMessage("CodeQuality", "IDE0051:Remove unused private members", Justification = "The record's generated ToString calls it.")]
    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append("Address = ").Append(Address).Append(", ConnectType = ").Append(ConnectType);
        if (Port is { } port) builder.Append(", Port = ").Append(port.ToString(CultureInfo.InvariantCulture));
        if (ConnectName is not null) builder.Append(", ConnectName = ").Append(ConnectName);
        if (GroupRoot is not null) builder.Append(", GroupRoot = ").Append(GroupRoot);
        if (UserRoot is not null) builder.Append(", UserRoot = ").Append(UserRoot);
        if (Groups is not null) builder.Append(", Groups = ").Append(string.Join(", ", Groups.Select(g => g.Name)));
        return true;
    }
}
