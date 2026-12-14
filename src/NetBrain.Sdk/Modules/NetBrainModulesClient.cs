// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using Community.NetBrain.Devices;
using Community.NetBrain.Http;
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.Modules;

/// <summary>Reads and changes the modules of devices and their attributes (Module Management); the same in every release family.</summary>
public class NetBrainModulesClient
{
    private const string AttributesPath = "/V1/CMDB/Modules/Attributes";
    private readonly NetBrainTransport? _transport;

    /// <summary>Initializes a client for a mock, which overrides the members it uses.</summary>
    protected NetBrainModulesClient()
    {
    }

    internal NetBrainModulesClient(NetBrainTransport transport) => _transport = transport;

    private protected NetBrainTransport Transport =>
        _transport ?? throw new InvalidOperationException("This client was made for a mock; override the members the test uses.");

    /// <summary>Answers the names of a device's modules (<c>GET /V1/CMDB/Modules</c>).</summary>
    /// <param name="hostname">The device.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The module names.</returns>
    /// <remarks>NetBrain's table names the list <c>moudules</c>, its sample <c>modules</c> (docs/upstream-defects.md); both are read.</remarks>
    public virtual Task<IReadOnlyList<string>> GetNamesAsync(string hostname, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(hostname);
        return Transport.SendAsync(NetBrainRequest.Get("/V1/CMDB/Modules").Query("hostname", hostname), DeviceDataJsonContext.Default.ModulesEnvelope,
            static reply => (IReadOnlyList<string>)(reply.Modules ?? reply.Misspelled ?? []), cancellationToken);
    }

    /// <summary>Answers a module of a device with its attributes (<c>GET /V1/CMDB/Modules/Attributes</c>).</summary>
    /// <param name="hostname">The device.</param>
    /// <param name="moduleName">The module's full name.</param>
    /// <param name="attributeName">One attribute (case-sensitive), or <see langword="null"/> for all.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The module.</returns>
    public virtual Task<NetBrainDeviceModule> GetAttributesAsync(string hostname, string moduleName, string? attributeName = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(hostname);
        ArgumentException.ThrowIfNullOrWhiteSpace(moduleName);
        NetBrainRequest request = NetBrainRequest.Get(AttributesPath)
            .Query("hostname", hostname)
            .Query("moduleName", moduleName)
            .Query("attributeName", string.IsNullOrWhiteSpace(attributeName) ? null : attributeName);
        return Transport.SendAsync(request, DeviceDataJsonContext.Default.ModuleAttributesEnvelope,
            reply => new NetBrainDeviceModule { Hostname = reply.Hostname ?? hostname, Name = moduleName, Attributes = ToAttributes(reply, moduleName) }, cancellationToken);
    }

    /// <summary>Sets one attribute of a module (<c>PUT /V1/CMDB/Modules/Attributes</c>).</summary>
    /// <param name="hostname">The device.</param>
    /// <param name="moduleName">The module's full name.</param>
    /// <param name="attributeName">The attribute, such as <c>descr</c> or a customized attribute; the slot name cannot be set.</param>
    /// <param name="value">The value.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    public virtual Task SetAttributeAsync(string hostname, string moduleName, string attributeName, string value, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(hostname);
        ArgumentException.ThrowIfNullOrWhiteSpace(moduleName);
        ArgumentException.ThrowIfNullOrWhiteSpace(attributeName);
        ArgumentNullException.ThrowIfNull(value);
        NetBrainRequest request = NetBrainRequest.Put(AttributesPath)
            .Body(new SetModuleAttributeRequest(hostname, moduleName, attributeName, value), DeviceDataJsonContext.Default.SetModuleAttributeRequest);
        return Transport.SendAsync(request, cancellationToken);
    }

    /// <summary>Adds a customized attribute to modules (<c>POST /V1/CMDB/Modules/Attributes</c>).</summary>
    /// <param name="attribute">The attribute; a table's columns go in <c>subDataType</c>, as the page describes.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    public virtual Task CreateAttributeAsync(NetBrainAttributeDefinition attribute, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(attribute);
        NetBrainRequest request = NetBrainRequest.Post(AttributesPath)
            .Body(AttributeDefinitionRequest.From(attribute, columnsInSubDataType: true), DeviceDataJsonContext.Default.AttributeDefinitionRequest);
        return Transport.SendAsync(request, cancellationToken);
    }

    /// <summary>Removes a customized attribute from modules (<c>DELETE /V1/CMDB/Modules/Attributes</c>).</summary>
    /// <param name="attributeName">The attribute's name (case-sensitive).</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    /// <remarks>
    /// The page's table lists the name as a query parameter; its examples send it in a JSON body, as this does
    /// (docs/upstream-defects.md).
    /// </remarks>
    public virtual Task DeleteAttributeAsync(string attributeName, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(attributeName);
        NetBrainRequest request = NetBrainRequest.Delete(AttributesPath)
            .Body(new DeleteModuleAttributeRequest(attributeName), DeviceDataJsonContext.Default.DeleteModuleAttributeRequest);
        return Transport.SendAsync(request, cancellationToken);
    }

    private static Dictionary<string, JsonElement> ToAttributes(ModuleAttributesEnvelope reply, string moduleName)
    {
        Dictionary<string, JsonElement> attributes = new(StringComparer.OrdinalIgnoreCase);
        if (reply.Attributes is { Count: > 0 } all)
        {
            // Keyed by module, as the interface call keys its reply by interface, or the module's attributes alone.
            IEnumerable<KeyValuePair<string, JsonElement>> source = all.TryGetValue(moduleName, out JsonElement one) && one.ValueKind == JsonValueKind.Object
                ? one.EnumerateObject().Select(p => new KeyValuePair<string, JsonElement>(p.Name, p.Value))
                : all;
            foreach (KeyValuePair<string, JsonElement> attribute in source) attributes[attribute.Key] = attribute.Value;
        }
        if (reply.AttributeName is { Length: > 0 } name && reply.ModuleAttributeValue is { } value) attributes[name] = value;
        return attributes;
    }
}
