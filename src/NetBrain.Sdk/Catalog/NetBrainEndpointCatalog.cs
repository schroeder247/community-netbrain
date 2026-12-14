// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Collections;
using System.Text.Json;
using Community.NetBrain.Http;
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.Catalog;

/// <summary>
/// Lists every endpoint NetBrain documents, release by release, as read from its documentation at the commits the SDK
/// pins (<c>tools/netbrain-sources.lock</c>). The SDK checks a raw call against it before sending, and the PowerShell
/// module lists it with <c>Get-NBApiEndpoint</c>. The catalog is the list of its endpoints, in path order.
/// </summary>
public sealed class NetBrainEndpointCatalog : IReadOnlyList<NetBrainEndpoint>
{
    private const string ResourceName = "Community.NetBrain.netbrain-api.json";
    private static readonly Lazy<NetBrainEndpointCatalog> s_default = new(Load);

    private readonly NetBrainEndpoint[] _endpoints;

    private NetBrainEndpointCatalog(IReadOnlyList<string> docVersions, NetBrainEndpoint[] endpoints)
    {
        DocVersions = docVersions;
        _endpoints = endpoints;
    }

    /// <summary>Gets the catalog built into this SDK.</summary>
    public static NetBrainEndpointCatalog Default => s_default.Value;

    /// <summary>Gets the documentation releases read, oldest first.</summary>
    public IReadOnlyList<string> DocVersions { get; }

    /// <summary>Gets how many endpoints the catalog holds.</summary>
    public int Count => _endpoints.Length;

    /// <summary>Gets the endpoint at a position, in path order.</summary>
    /// <param name="index">The position, from 0.</param>
    /// <returns>The endpoint.</returns>
    public NetBrainEndpoint this[int index] => _endpoints[index];

    /// <summary>Answers the catalog of the endpoints a release family documents.</summary>
    /// <param name="version">The family.</param>
    /// <returns>Its endpoints, as a catalog of the same documentation releases.</returns>
    public NetBrainEndpointCatalog For(NetBrainServiceVersion version) => new(DocVersions, [.. _endpoints.Where(e => e.IsAvailableIn(version))]);

    /// <summary>Enumerates the endpoints, in path order.</summary>
    /// <returns>The enumerator.</returns>
    public IEnumerator<NetBrainEndpoint> GetEnumerator() => ((IEnumerable<NetBrainEndpoint>)_endpoints).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    /// <summary>
    /// Answers the documented endpoint a concrete call matches, such as <c>GET /V1/CMDB/Discovery/Tasks/core/Status</c>,
    /// or <see langword="null"/>. A literal segment wins over a parameter where both match.
    /// </summary>
    /// <param name="method">The HTTP method.</param>
    /// <param name="path">The path under <c>/ServicesAPI/API</c>; a query is ignored.</param>
    /// <returns>The endpoint, or <see langword="null"/>.</returns>
    public NetBrainEndpoint? Find(HttpMethod method, string path)
    {
        ArgumentNullException.ThrowIfNull(method);
        ArgumentNullException.ThrowIfNull(path);
        int query = path.IndexOf('?', StringComparison.Ordinal);
        string[] segments = Segments(query >= 0 ? path[..query] : path);
        NetBrainEndpoint? best = null;
        int bestParameters = int.MaxValue;
        foreach (NetBrainEndpoint endpoint in _endpoints)
        {
            if (!string.Equals(endpoint.Method.Method, method.Method, StringComparison.OrdinalIgnoreCase)) continue;
            string[] template = Segments(endpoint.Path);
            if (template.Length != segments.Length) continue;
            int parameters = 0;
            bool match = true;
            for (int i = 0; i < template.Length && match; i++)
            {
                if (template[i] is ['{', ..]) parameters++;
                else match = string.Equals(template[i], segments[i], StringComparison.OrdinalIgnoreCase);
            }
            if (match && parameters < bestParameters)
            {
                best = endpoint;
                bestParameters = parameters;
            }
        }
        return best;
    }

    private static string[] Segments(string path) => path.Split('/', StringSplitOptions.RemoveEmptyEntries);

    private static NetBrainEndpointCatalog Load()
    {
        using Stream stream = typeof(NetBrainEndpointCatalog).Assembly.GetManifestResourceStream(ResourceName)
            ?? throw new InvalidOperationException("The endpoint catalog is not embedded in this build of the SDK.");
        CatalogWire wire = JsonSerializer.Deserialize(stream, NetBrainJsonContext.Default.CatalogWire)
            ?? throw new InvalidDataException("The embedded endpoint catalog is empty.");
        NetBrainEndpoint[] endpoints = [.. (wire.Endpoints ?? []).Select(e => new NetBrainEndpoint
        {
            Method = HttpMethod.Parse(e.Method),
            Path = e.Path,
            Area = e.Area,
            Name = e.Name,
            ServiceVersions = [.. (e.Families ?? []).Select(Enum.Parse<NetBrainServiceVersion>)],
            DocVersions = e.Versions ?? [],
        })];
        return new NetBrainEndpointCatalog(wire.DocVersions ?? [], endpoints);
    }
}
