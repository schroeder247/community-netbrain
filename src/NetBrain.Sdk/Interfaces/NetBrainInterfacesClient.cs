// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using Community.NetBrain.Devices;
using Community.NetBrain.Http;
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.Interfaces;

/// <summary>
/// Reads and changes the interfaces of devices and their attributes (Device Interfaces Management); the same in every
/// release family.
/// </summary>
public class NetBrainInterfacesClient
{
    private const string AttributesPath = "/V1/CMDB/Interfaces/Attributes";
    private readonly NetBrainTransport? _transport;

    /// <summary>Initializes a client for a mock, which overrides the members it uses.</summary>
    protected NetBrainInterfacesClient()
    {
    }

    internal NetBrainInterfacesClient(NetBrainTransport transport) => _transport = transport;

    private protected NetBrainTransport Transport =>
        _transport ?? throw new InvalidOperationException("This client was made for a mock; override the members the test uses.");

    /// <summary>Answers the names of a device's interfaces (<c>GET /V1/CMDB/Interfaces</c>).</summary>
    /// <param name="hostname">The device.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The interface names.</returns>
    public virtual Task<IReadOnlyList<string>> GetNamesAsync(string hostname, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(hostname);
        return Transport.SendAsync(NetBrainRequest.Get("/V1/CMDB/Interfaces").Query("hostname", hostname), DeviceDataJsonContext.Default.InterfacesEnvelope,
            static reply => (IReadOnlyList<string>)(reply.Interfaces ?? []), cancellationToken);
    }

    /// <summary>Answers a device's interfaces with their attributes (<c>GET /V1/CMDB/Interfaces/Attributes</c>).</summary>
    /// <param name="hostname">The device.</param>
    /// <param name="interfaceName">One interface by its full name, or <see langword="null"/> for all.</param>
    /// <param name="type">Which kind of interface; <see cref="NetBrainInterfaceType.Physical"/>, NetBrain's default, when <see langword="null"/>.</param>
    /// <param name="attributeName">One attribute (case-sensitive), or <see langword="null"/> for all.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>One entry per interface.</returns>
    /// <remarks>
    /// NetBrain's table describes the reply as <c>attributeName</c> and <c>interfaceAttributeValue</c>, its sample as
    /// <c>attributes</c> by interface name (docs/upstream-defects.md); both are read. Physical interfaces are asked for by
    /// leaving the type out, as the page says to: its R10.1 and later text names that type differently from its own
    /// error examples (<c>intfs</c>).
    /// </remarks>
    public virtual Task<IReadOnlyList<NetBrainInterface>> GetAttributesAsync(string hostname, string? interfaceName = null, NetBrainInterfaceType? type = null,
        string? attributeName = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(hostname);
        NetBrainRequest request = NetBrainRequest.Get(AttributesPath)
            .Query("hostname", hostname)
            .Query("interfaceName", string.IsNullOrWhiteSpace(interfaceName) ? null : interfaceName)
            .Query("interfaceType", type is null or NetBrainInterfaceType.Physical ? null : TypeName(type.Value))
            .Query("attributeName", string.IsNullOrWhiteSpace(attributeName) ? null : attributeName);
        return Transport.SendAsync(request, DeviceDataJsonContext.Default.InterfaceAttributesEnvelope, reply => ToInterfaces(reply, hostname, interfaceName), cancellationToken);
    }

    /// <summary>Sets one attribute of an interface (<c>PUT /V1/CMDB/Interfaces/Attributes</c>).</summary>
    /// <param name="hostname">The device.</param>
    /// <param name="interfaceName">The interface's full name.</param>
    /// <param name="attributeName">The attribute, such as <c>descr</c> or a customized attribute; the name and addresses cannot be set.</param>
    /// <param name="value">The value.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    /// <remarks>NetBrain's table spells the interface <c>InterfaceName</c>; its examples send <c>interfaceName</c>, as this does.</remarks>
    public virtual Task SetAttributeAsync(string hostname, string interfaceName, string attributeName, string value, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(hostname);
        ArgumentException.ThrowIfNullOrWhiteSpace(interfaceName);
        ArgumentException.ThrowIfNullOrWhiteSpace(attributeName);
        ArgumentNullException.ThrowIfNull(value);
        NetBrainRequest request = NetBrainRequest.Put(AttributesPath)
            .Body(new SetInterfaceAttributeRequest(hostname, interfaceName, attributeName, value), DeviceDataJsonContext.Default.SetInterfaceAttributeRequest);
        return Transport.SendAsync(request, cancellationToken);
    }

    /// <summary>Adds a customized attribute to one kind of interface (<c>POST /V1/CMDB/Interfaces/Attributes</c>).</summary>
    /// <param name="type">The kind of interface the attribute belongs to.</param>
    /// <param name="attribute">The attribute; a table's columns go in <c>subDataType</c>, as the page describes.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    /// <remarks>
    /// The 8.x and R11 headings spell the path <c>/V1/CMDB/Interface/Attributes</c>; the address lines and examples use
    /// <c>Interfaces</c>, which this calls. The table spells the type <c>InterfaceType</c>, the full example and NetBrain's
    /// own error <c>interfaceType</c>, which this sends (docs/upstream-defects.md).
    /// </remarks>
    public virtual Task CreateAttributeAsync(NetBrainInterfaceType type, NetBrainAttributeDefinition attribute, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(attribute);
        NetBrainRequest request = NetBrainRequest.Post(AttributesPath)
            .Body(AttributeDefinitionRequest.From(attribute, columnsInSubDataType: true, TypeName(type)), DeviceDataJsonContext.Default.AttributeDefinitionRequest);
        return Transport.SendAsync(request, cancellationToken);
    }

    /// <summary>Removes a customized attribute from one kind of interface (<c>DELETE /V1/CMDB/Interfaces/Attributes</c>).</summary>
    /// <param name="type">The kind of interface the attribute belongs to.</param>
    /// <param name="attributeName">The attribute's name (case-sensitive).</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    /// <remarks>
    /// The page's heading and address line write the parameters as path segments; its examples send them as a query,
    /// as this does (docs/upstream-defects.md).
    /// </remarks>
    public virtual Task DeleteAttributeAsync(NetBrainInterfaceType type, string attributeName, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(attributeName);
        return Transport.SendAsync(NetBrainRequest.Delete(AttributesPath).Query("interfaceType", TypeName(type)).Query("attributeName", attributeName), cancellationToken);
    }

    /// <summary>Answers NetBrain's name of a kind of interface.</summary>
    private protected static string TypeName(NetBrainInterfaceType type) => type switch
    {
        NetBrainInterfaceType.Physical => "intfs",
        NetBrainInterfaceType.Ipv4 => "ipIntfs",
        NetBrainInterfaceType.Ipv6 => "ip6Intfs",
        NetBrainInterfaceType.IpsecVpn => "ipsecVpnIntfs",
        NetBrainInterfaceType.GreVpn => "greVpnIntfs",
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Not an interface type."),
    };

    private static IReadOnlyList<NetBrainInterface> ToInterfaces(InterfaceAttributesEnvelope reply, string hostname, string? interfaceName)
    {
        string device = reply.Hostname ?? hostname;
        if (reply.Attributes is { Count: > 0 } attributes)
        {
            // The sample keys the attributes by interface; a reply of one interface's attributes alone is read as that one.
            if (attributes.Values.All(v => v.ValueKind == JsonValueKind.Object))
                return [.. attributes.Select(a => new NetBrainInterface { Hostname = device, Name = a.Key, Attributes = Properties(a.Value) })];
            return [new NetBrainInterface { Hostname = device, Name = interfaceName ?? string.Empty, Attributes = new Dictionary<string, JsonElement>(attributes, StringComparer.OrdinalIgnoreCase) }];
        }
        if (reply.AttributeName is { Length: > 0 } name && reply.InterfaceAttributeValue is { } value)
            return [new NetBrainInterface { Hostname = device, Name = interfaceName ?? string.Empty, Attributes = new Dictionary<string, JsonElement>(StringComparer.OrdinalIgnoreCase) { [name] = value } }];
        return [];
    }

    private static Dictionary<string, JsonElement> Properties(JsonElement value) =>
        value.EnumerateObject().ToDictionary(p => p.Name, p => p.Value, StringComparer.OrdinalIgnoreCase);
}
