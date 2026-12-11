// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Collections;
using System.Management.Automation;
using Community.NetBrain.Users;

namespace Community.NetBrain.PowerShell;

/// <summary>
/// Lets a parameter that takes the SDK's tenant access (<see cref="NetBrainUserTenantAccess"/>) or external groups
/// (<see cref="NetBrainExternalGroup"/>) take hashtables, nested lists included: PowerShell makes a record from a
/// hashtable through its setters, but cannot turn an array into the <see cref="IReadOnlyList{T}"/> the records hold.
/// A group parameter also takes the groups Find-NBExternalGroup writes.
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
public sealed class NetBrainRecordTransformationAttribute : ArgumentTransformationAttribute
{
    /// <summary>Initializes the transformation for a parameter of <paramref name="recordType"/> items.</summary>
    /// <param name="recordType"><see cref="NetBrainUserTenantAccess"/> or <see cref="NetBrainExternalGroup"/>.</param>
    public NetBrainRecordTransformationAttribute(Type recordType)
    {
        ArgumentNullException.ThrowIfNull(recordType);
        if (recordType != typeof(NetBrainUserTenantAccess) && recordType != typeof(NetBrainExternalGroup))
            throw new ArgumentException("Not a record this transformation makes: " + recordType.Name + ".", nameof(recordType));
        RecordType = recordType;
    }

    /// <summary>Gets the type of the parameter's items.</summary>
    public Type RecordType { get; }

    /// <inheritdoc/>
    public override object? Transform(EngineIntrinsics engineIntrinsics, object? inputData) => inputData is null ? null
        : RecordType == typeof(NetBrainUserTenantAccess) ? (object)Items(inputData).Select(Tenant).ToArray()
        : Items(inputData).Select(Group).ToArray();

    private static NetBrainUserTenantAccess Tenant(object item) => Unwrap(item) switch
    {
        NetBrainUserTenantAccess tenant => tenant,
        IDictionary map => new NetBrainUserTenantAccess
        {
            TenantName = Text(Fields(map, "tenant", "TenantName", "IsTenantAdmin", "AllowCreateDomain", "Domains"), "TenantName")
                ?? throw new ArgumentTransformationMetadataException("A tenant needs its TenantName."),
            IsTenantAdmin = Flag(map, "IsTenantAdmin") ?? false,
            AllowCreateDomain = Flag(map, "AllowCreateDomain"),
            Domains = Find(map, "Domains") is { } domains ? [.. Items(domains).Select(Domain)] : null,
        },
        var other => throw Unexpected("tenant", other),
    };

    private static NetBrainUserDomainAccess Domain(object item) => Unwrap(item) switch
    {
        NetBrainUserDomainAccess domain => domain,
        IDictionary map => new NetBrainUserDomainAccess
        {
            DomainName = Text(Fields(map, "domain", "DomainName", "DomainRoles"), "DomainName")
                ?? throw new ArgumentTransformationMetadataException("A domain needs its DomainName."),
            DomainRoles = Texts(map, "DomainRoles") ?? [],
        },
        var other => throw Unexpected("domain", other),
    };

    private static NetBrainExternalGroup Group(object item) => Unwrap(item) switch
    {
        NetBrainExternalGroup group => group,
        NetBrainExternalGroupMatch found => new NetBrainExternalGroup { Name = found.Name, GroupName = found.Name, Path = found.Path, SystemRoles = found.SystemRoles, PortalOnly = found.PortalOnly },
        IDictionary map => new NetBrainExternalGroup
        {
            Name = Text(Fields(map, "group", "Id", "Name", "GroupName", "Path", "SystemRoles", "PortalOnly", "Tenants", "IsSystemAdmin", "IsSystemManager", "IsUserManager"), "Name")
                ?? throw new ArgumentTransformationMetadataException("A group needs its Name."),
            Id = Text(map, "Id"),
            GroupName = Text(map, "GroupName") ?? Text(map, "Name"),
            Path = Text(map, "Path"),
            SystemRoles = Texts(map, "SystemRoles"),
            PortalOnly = Flag(map, "PortalOnly"),
            Tenants = Find(map, "Tenants") is { } tenants ? [.. Items(tenants).Select(GroupTenant)] : null,
            IsSystemAdmin = Flag(map, "IsSystemAdmin"),
            IsSystemManager = Flag(map, "IsSystemManager"),
            IsUserManager = Flag(map, "IsUserManager"),
        },
        var other => throw Unexpected("group", other),
    };

    private static NetBrainExternalGroupTenant GroupTenant(object item) => Unwrap(item) switch
    {
        NetBrainExternalGroupTenant tenant => tenant,
        IDictionary map => new NetBrainExternalGroupTenant
        {
            Id = Text(Fields(map, "group tenant", "Id", "Roles", "Domains"), "Id")
                ?? throw new ArgumentTransformationMetadataException("A group's tenant needs its Id."),
            Roles = Texts(map, "Roles"),
            Domains = Find(map, "Domains") is { } domains ? [.. Items(domains).Select(GroupDomain)] : null,
        },
        var other => throw Unexpected("group tenant", other),
    };

    private static NetBrainExternalGroupDomain GroupDomain(object item) => Unwrap(item) switch
    {
        NetBrainExternalGroupDomain domain => domain,
        IDictionary map => new NetBrainExternalGroupDomain
        {
            Id = Text(Fields(map, "group domain", "Id", "Roles"), "Id")
                ?? throw new ArgumentTransformationMetadataException("A group's domain needs its Id."),
            Roles = Texts(map, "Roles"),
        },
        var other => throw Unexpected("group domain", other),
    };

    private static object Unwrap(object item) => item is PSObject wrapped ? wrapped.BaseObject : item;

    /// <summary>One item, or each item of an array or list (a hashtable is one item, not its entries).</summary>
    private static IEnumerable<object> Items(object input) => Unwrap(input) switch
    {
        IDictionary or string => [input],
        IEnumerable many => many.Cast<object>().Where(i => i is not null),
        _ => [input],
    };

    /// <summary>Refuses a key the record does not have, so a misspelt one is not silently dropped.</summary>
    private static IDictionary Fields(IDictionary map, string what, params string[] names)
    {
        foreach (object key in map.Keys)
        {
            string name = LanguagePrimitives.ConvertTo<string>(key);
            if (!names.Contains(name, StringComparer.OrdinalIgnoreCase))
                throw new ArgumentTransformationMetadataException("A " + what + " has no field '" + name + "'; it has " + string.Join(", ", names) + ".");
        }
        return map;
    }

    private static object? Find(IDictionary map, string name)
    {
        foreach (DictionaryEntry entry in map)
        {
            if (string.Equals(LanguagePrimitives.ConvertTo<string>(entry.Key), name, StringComparison.OrdinalIgnoreCase)) return entry.Value;
        }
        return null;
    }

    private static string? Text(IDictionary map, string name) => Find(map, name) is { } value ? LanguagePrimitives.ConvertTo<string>(value) : null;

    private static bool? Flag(IDictionary map, string name) => Find(map, name) is { } value ? LanguagePrimitives.ConvertTo<bool>(value) : null;

    private static string[]? Texts(IDictionary map, string name) => Find(map, name) is { } value ? LanguagePrimitives.ConvertTo<string[]>(value) : null;

    private static ArgumentTransformationMetadataException Unexpected(string what, object value) =>
        new("A " + what + " is a hashtable or the record itself, not " + value.GetType().Name + ".");
}
