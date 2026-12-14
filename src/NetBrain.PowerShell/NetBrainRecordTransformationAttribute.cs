// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Collections;
using System.Globalization;
using System.Management.Automation;
using System.Reflection;
using System.Runtime.CompilerServices;
using Community.NetBrain.Users;

namespace Community.NetBrain.PowerShell;

/// <summary>
/// Lets a parameter that takes one of the SDK's records take hashtables, nested records and lists included: PowerShell
/// makes a record from a hashtable through its setters, but cannot turn an array into the <see cref="IReadOnlyList{T}"/>
/// the records hold, and skips their required members. A key the record does not have is refused, so a misspelt one is
/// not dropped, and a required member left out is named. An abstract record with a <c>Mode</c>, such as a trigger's
/// map, is made as the concrete record of the hashtable's <c>Mode</c> key. A group parameter also takes the groups
/// Find-NBExternalGroup writes. One input gives one record; an array or list gives an array.
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
public sealed class NetBrainRecordTransformationAttribute : ArgumentTransformationAttribute
{
    /// <summary>Initializes the transformation for a parameter of <paramref name="recordType"/> items.</summary>
    /// <param name="recordType">A record of the SDK that has a parameterless constructor, or an abstract one with a <c>Mode</c>.</param>
    public NetBrainRecordTransformationAttribute(Type recordType)
    {
        ArgumentNullException.ThrowIfNull(recordType);
        if (!IsRecord(recordType) && Kinds(recordType).Count == 0) throw new ArgumentException("Not a record of the SDK this transformation makes: " + recordType.Name + ".", nameof(recordType));
        RecordType = recordType;
    }

    /// <summary>Gets the type of the parameter's items.</summary>
    public Type RecordType { get; }

    /// <inheritdoc/>
    public override object? Transform(EngineIntrinsics engineIntrinsics, object? inputData)
    {
        if (inputData is null) return null;
        if (Unwrap(inputData) is IDictionary or string || Unwrap(inputData) is not IEnumerable) return One(RecordType, inputData);
        object[] items = [.. Items(inputData).Select(i => One(RecordType, i))];
        Array typed = Array.CreateInstance(RecordType, items.Length);
        items.CopyTo(typed, 0);
        return typed;
    }

    private static object One(Type type, object item) =>
        type == typeof(NetBrainUserTenantAccess) ? Tenant(item)
        : type == typeof(NetBrainExternalGroup) ? Group(item)
        : Build(type, item);

    /// <summary>Makes any other record from a hashtable through its settable properties.</summary>
    private static object Build(Type type, object item)
    {
        object value = Unwrap(item);
        if (type.IsInstanceOfType(value)) return value;
        if (value is not IDictionary map) throw Unexpected(Describe(type), value);
        if (type.IsAbstract) return Build(Concrete(type, map, out IDictionary rest), rest);
        Dictionary<string, PropertyInfo> settable = type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(static p => p.SetMethod is { IsPublic: true } && p.GetIndexParameters().Length == 0)
            .ToDictionary(static p => p.Name, StringComparer.OrdinalIgnoreCase);
        object record = Activator.CreateInstance(type)!;
        HashSet<string> given = new(StringComparer.OrdinalIgnoreCase);
        foreach (DictionaryEntry entry in map)
        {
            string name = LanguagePrimitives.ConvertTo<string>(entry.Key);
            if (!settable.TryGetValue(name, out PropertyInfo? property))
                throw new ArgumentTransformationMetadataException("A " + Describe(type) + " has no field '" + name + "'; it has " + string.Join(", ", settable.Keys.Order(StringComparer.Ordinal)) + ".");
            try
            {
                property.SetValue(record, Convert(entry.Value, property.PropertyType));
            }
            catch (Exception e) when (e is TargetInvocationException { InnerException: ArgumentException } or ArgumentException or PSInvalidCastException)
            {
                Exception cause = e is TargetInvocationException { InnerException: { } inner } ? inner : e;
                throw new ArgumentTransformationMetadataException("A " + Describe(type) + "'s " + property.Name + ": " + cause.Message, cause);
            }
            given.Add(property.Name);
        }
        foreach (PropertyInfo required in settable.Values.Where(static p => p.IsDefined(typeof(RequiredMemberAttribute), false)))
        {
            if (!given.Contains(required.Name)) throw new ArgumentTransformationMetadataException("A " + Describe(type) + " needs its " + required.Name + ".");
        }
        return record;
    }

    private static object? Convert(object? value, Type type)
    {
        value = value is PSObject wrapped ? wrapped.BaseObject : value;
        if (value is null) return null;
        if (type != typeof(string) && ItemType(type) is { } itemType)
        {
            object?[] items = [.. Items(value).Select(i => Convert(i, itemType))];
            Array typed = Array.CreateInstance(itemType, items.Length);
            items.CopyTo(typed, 0);
            return typed;
        }
        Type plain = Nullable.GetUnderlyingType(type) ?? type;
        if (IsRecord(plain) && value is IDictionary) return One(plain, value);
        return LanguagePrimitives.ConvertTo(value, type, CultureInfo.InvariantCulture);
    }

    /// <summary>The items' type of an array or of a list interface an array implements.</summary>
    private static Type? ItemType(Type type)
    {
        if (type.IsArray) return type.GetElementType();
        if (!type.IsGenericType) return null;
        Type definition = type.GetGenericTypeDefinition();
        return definition == typeof(IEnumerable<>) || definition == typeof(IReadOnlyList<>) || definition == typeof(IReadOnlyCollection<>)
            || definition == typeof(IList<>) || definition == typeof(ICollection<>) ? type.GetGenericArguments()[0] : null;
    }

    /// <summary>The concrete record a hashtable's <c>Mode</c> names, and the hashtable without it.</summary>
    private static Type Concrete(Type type, IDictionary map, out IDictionary rest)
    {
        Dictionary<object, Type> kinds = Kinds(type);
        Type modeType = kinds.Keys.First().GetType();
        object? mode = Find(map, "Mode");
        object? wanted = null;
        try
        {
            if (mode is not null) wanted = LanguagePrimitives.ConvertTo(mode, modeType, CultureInfo.InvariantCulture);
        }
        catch (PSInvalidCastException)
        {
        }
        if (wanted is null || !kinds.TryGetValue(wanted, out Type? concrete))
            throw new ArgumentTransformationMetadataException("A " + Describe(type) + " hashtable needs its Mode, one of " + string.Join(", ", kinds.Keys) + ".");
        rest = new Hashtable(StringComparer.OrdinalIgnoreCase);
        foreach (DictionaryEntry entry in map)
        {
            if (!string.Equals(LanguagePrimitives.ConvertTo<string>(entry.Key), "Mode", StringComparison.OrdinalIgnoreCase)) rest[entry.Key] = entry.Value;
        }
        return concrete;
    }

    /// <summary>The concrete records of an abstract one, by the <c>Mode</c> each answers; none for any other type.</summary>
    private static Dictionary<object, Type> Kinds(Type type)
    {
        Dictionary<object, Type> kinds = [];
        if (!type.IsAbstract || type.GetProperty("Mode") is null || type.Assembly != typeof(NetBrainClient).Assembly) return kinds;
        foreach (Type concrete in type.Assembly.GetExportedTypes().Where(t => t.IsSubclassOf(type) && IsRecord(t)))
        {
            if (concrete.GetProperty("Mode")?.GetValue(Activator.CreateInstance(concrete)) is { } mode) kinds[mode] = concrete;
        }
        return kinds;
    }

    private static bool IsRecord(Type type) =>
        type.IsClass && !type.IsAbstract && type.Assembly == typeof(NetBrainClient).Assembly && type.GetConstructor(Type.EmptyTypes) is not null;

    private static string Describe(Type type) => type.Name.StartsWith("NetBrain", StringComparison.Ordinal) ? type.Name["NetBrain".Length..] : type.Name;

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
