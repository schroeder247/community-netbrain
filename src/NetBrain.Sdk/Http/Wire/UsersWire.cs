// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Community.NetBrain.Users;

namespace Community.NetBrain.Http.Wire;

internal sealed class UsersEnvelope : NetBrainEnvelope
{
    public List<NetBrainUser>? UserData { get; set; }
}

/// <summary>A user account as Add User and Update User take it; the password is sent, never printed.</summary>
internal sealed record UserRequest(
    [property: JsonPropertyName("username")] string UserName,
    string Email,
    string FirstName,
    string LastName,
    string? Password,
    string? AuthenticationServer,
    string? ExternalUserIdentity,
    string? PhoneNumber,
    string? Department,
    string? Description,
    bool? AllowChangePassword,
    string? DeactivatedTime,
    bool? IsSystemAdmin,
    IReadOnlyList<NetBrainUserTenantAccess>? Tenants)
{
    /// <summary>The request for <paramref name="user"/>; a new account gets NetBrain's two required flags, false when unset.</summary>
    public static UserRequest From(NetBrainUserDefinition user, bool create) => new(
        user.UserName,
        user.Email,
        user.FirstName,
        user.LastName,
        user.Password,
        user.AuthenticationServer,
        create ? user.ExternalUserIdentity : null,
        user.PhoneNumber,
        user.Department,
        user.Description,
        create ? user.AllowChangePassword ?? false : user.AllowChangePassword,
        user.DeactivatedTime,
        create ? user.IsSystemAdmin ?? false : user.IsSystemAdmin,
        user.Tenants);

    [System.Diagnostics.CodeAnalysis.SuppressMessage("CodeQuality", "IDE0051:Remove unused private members", Justification = "The record's generated ToString calls it.")]
    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append("UserName = ").Append(UserName);
        if (AuthenticationServer is not null) builder.Append(", AuthenticationServer = ").Append(AuthenticationServer);
        return true;
    }
}

internal sealed class UsageReportEnvelope : NetBrainEnvelope
{
    public List<NetBrainUserUsage>? UsageReport { get; set; }
}

internal sealed class UsageDetailsEnvelope : NetBrainEnvelope
{
    public List<NetBrainUserSession>? UsageDetails { get; set; }
}

internal sealed record SyncExternalUsersRequest(IReadOnlyList<NetBrainAuthenticationType> ExternalServerType);

internal sealed class RolesEnvelope : NetBrainEnvelope
{
    public List<NetBrainRole>? RoleData { get; set; }
}

internal sealed record RoleRequest(string RoleName, string? NewRoleName, string? Description, IReadOnlyList<NetBrainPrivilege>? Privileges);

internal sealed class DeviceAccessPoliciesEnvelope : NetBrainEnvelope
{
    public List<NetBrainDeviceAccessPolicy>? Policies { get; set; }
}

/// <summary>A device access policy as Add and Update take it: sites are written as objects, where replies list ids.</summary>
internal sealed record DeviceAccessPolicyRequest(
    string Name,
    string? NewName,
    string? Description,
    IReadOnlyList<NetBrainDeviceAccessPrivilege> Privileges,
    DeviceAccessScopeWire Scope)
{
    public static DeviceAccessPolicyRequest From(NetBrainDeviceAccessPolicyDefinition policy, string? newName)
    {
        IReadOnlyList<SiteItemWire> sites =
        [
            .. (policy.SiteIds ?? []).Select(id => new SiteItemWire(id, null)),
            .. (policy.SitePaths ?? []).Select(path => new SiteItemWire(null, path)),
        ];
        DeviceAccessScopeWire scope = sites.Count == 0
            ? new DeviceAccessScopeWire(NetBrainDeviceAccessScopeType.AllDevices, null)
            : new DeviceAccessScopeWire(NetBrainDeviceAccessScopeType.Sites, sites);
        return new DeviceAccessPolicyRequest(policy.Name, newName, policy.Description, policy.Privileges, scope);
    }
}

internal sealed record DeviceAccessScopeWire(NetBrainDeviceAccessScopeType Type, IReadOnlyList<SiteItemWire>? Items);

internal sealed record SiteItemWire(string? SiteId, string? SitePath);

internal sealed class PolicyNamesEnvelope : NetBrainEnvelope
{
    public List<string>? Policies { get; set; }
}

internal sealed class PolicyUsersEnvelope : NetBrainEnvelope
{
    public List<NetBrainUserReference>? Users { get; set; }
}

internal sealed record UserPoliciesRequest(string? AuthenticationServer, string UserName, IReadOnlyList<string> Policies);

internal sealed class ExternalAuthenticationEnvelope : NetBrainEnvelope
{
    public NetBrainExternalAuthentication? ExternalAuth { get; set; }
}

/// <summary>A configuration as Save External Authentication's example writes it; the test password is sent, never printed.</summary>
internal sealed record SaveExternalAuthRequest(
    NetBrainExternalServer BusinessObj,
    string? Id,
    string Alias,
    [property: JsonPropertyName("desc")] string? Description,
    NetBrainAuthenticationType Type,
    bool? Enabled,
    string? TestUserName,
    string? TestPassword)
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("CodeQuality", "IDE0051:Remove unused private members", Justification = "The record's generated ToString calls it.")]
    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append("Alias = ").Append(Alias).Append(", Type = ").Append(Type).Append(", BusinessObj = ").Append(BusinessObj);
        if (TestUserName is not null) builder.Append(", TestUserName = ").Append(TestUserName);
        return true;
    }
}

/// <summary>The server as Search Group takes it: its connection only, with the connect password, which is never printed.</summary>
internal sealed record SearchServerWire(
    string Address,
    [property: JsonPropertyName("group_root")] string? GroupRoot,
    [property: JsonPropertyName("user_root")] string? UserRoot,
    NetBrainExternalConnectType ConnectType,
    int? Port,
    string? ConnectName,
    [property: JsonPropertyName("connectPwd")] string? ConnectPassword)
{
    public static SearchServerWire From(NetBrainExternalServer server) =>
        new(server.Address, server.GroupRoot, server.UserRoot, server.ConnectType, server.Port, server.ConnectName, server.ConnectPassword);

    [System.Diagnostics.CodeAnalysis.SuppressMessage("CodeQuality", "IDE0051:Remove unused private members", Justification = "The record's generated ToString calls it.")]
    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append("Address = ").Append(Address);
        if (ConnectName is not null) builder.Append(", ConnectName = ").Append(ConnectName);
        return true;
    }
}

internal sealed record SearchGroupRequest(NetBrainAuthenticationType Type, int PageIndex, string Keyword, SearchServerWire BusinessObj);

internal sealed class GroupSearchEnvelope : NetBrainEnvelope
{
    public GroupSearchPage? Group { get; set; }
}

internal sealed class GroupSearchPage
{
    public List<NetBrainExternalGroupMatch>? Content { get; set; }

    public int? Total { get; set; }

    public bool? NeedMore { get; set; }

    public bool? OverLimit { get; set; }
}

/// <summary>
/// Reads a time NetBrain writes as ISO 8601 text (<c>2022-03-22T19:52:53.605Z</c>), and anything else (an empty string,
/// a number) as no time rather than a failed reply.
/// </summary>
internal sealed class LenientTimeConverter : JsonConverter<DateTimeOffset?>
{
    public override DateTimeOffset? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.String)
        {
            reader.Skip();
            return null;
        }
        return DateTimeOffset.TryParse(reader.GetString(), CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out DateTimeOffset value) ? value : null;
    }

    public override void Write(Utf8JsonWriter writer, DateTimeOffset? value, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);
        if (value is { } time) writer.WriteStringValue(time);
        else writer.WriteNullValue();
    }
}
