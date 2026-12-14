// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Runtime.CompilerServices;
using Community.NetBrain.Http;

namespace Community.NetBrain.Search;

/// <summary>Searches NetBrain (R12 and later): device names matching a keyword, as NetBrain's own search box finds them.</summary>
public class NetBrainSearchClient
{
    private readonly NetBrainTransport? _transport;

    /// <summary>Initializes a client for a mock, which overrides the members it uses.</summary>
    protected NetBrainSearchClient()
    {
    }

    internal NetBrainSearchClient(NetBrainTransport transport) => _transport = transport;

    private protected NetBrainTransport Transport =>
        _transport ?? throw new InvalidOperationException("This client was made for a mock; override the members the test uses.");

    /// <summary>The most names Search answers per call (10 to 100; 50 when not asked).</summary>
    private const int SearchPage = 100;

    /// <summary>Lists the names of devices matching a keyword (<c>GET /V3/CMDB/Search</c>), a page at a time as the caller reads.</summary>
    /// <param name="keyword">The keyword; NetBrain reads its first 10 characters.</param>
    /// <param name="cancellationToken">Cancels the listing.</param>
    /// <returns>The devices' names, in NetBrain's order.</returns>
    /// <remarks>
    /// Asks for 100 names at a time. NetBrain describes <c>index</c> as the last record a call scanned plus 1
    /// (R12.3a/Search Management/Get Search Results API.md:31) but names no such field in its reply; so the next call
    /// starts after the reply's <c>index</c> where a server sends one, else after the names answered. Reading ends when a
    /// page holds fewer than asked, is empty, or begins as the one before it did (a server that ignores <c>index</c>).
    /// Take what you need with the stream's operators (<c>Take</c>, <c>Skip</c>); reading stops asking NetBrain.
    /// </remarks>
    public virtual IAsyncEnumerable<string> EnumerateDevicesAsync(string keyword, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(keyword);
        return SearchPagesAsync(keyword, cancellationToken);
    }

    private async IAsyncEnumerable<string> SearchPagesAsync(string keyword, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        string? previousFirst = null;
        for (int index = 0; ;)
        {
            NetBrainRequest request = NetBrainRequest.Get("/V3/CMDB/Search").Query("keyword", keyword).Query("limit", SearchPage).Query("index", index);
            (List<string> page, int? scanned) = await Transport.SendAsync(request, SearchJsonContext.Default.SearchEnvelope,
                static reply => ((List<string>)[.. (reply.SearchResult?.Devices ?? []).Select(d => d.DeviceName).OfType<string>()], reply.Index), cancellationToken).ConfigureAwait(false);
            if (page.Count == 0 || (index > 0 && string.Equals(page[0], previousFirst, StringComparison.Ordinal))) yield break;
            previousFirst = page[0];
            foreach (string name in page) yield return name;
            if (page.Count < SearchPage) yield break;
            index = scanned is { } last && last >= index ? last + 1 : index + page.Count;
        }
    }
}
