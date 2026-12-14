// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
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

    /// <summary>Answers the names of devices matching a keyword (<c>GET /V3/CMDB/Search</c>).</summary>
    /// <param name="keyword">The keyword; NetBrain reads its first 10 characters.</param>
    /// <param name="limit">How many names to answer, 10 to 100; NetBrain's default (50) when <see langword="null"/>.</param>
    /// <param name="index">Where to start in NetBrain's results; the first when <see langword="null"/>.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The devices' names.</returns>
    public virtual Task<IReadOnlyList<string>> SearchDevicesAsync(string keyword, int? limit = null, int? index = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(keyword);
        if (limit is < 10 or > 100) throw new ArgumentOutOfRangeException(nameof(limit), limit, "NetBrain answers 10 to 100 names to a search.");
        if (index is < 0) throw new ArgumentOutOfRangeException(nameof(index), index, "The index cannot be negative.");
        NetBrainRequest request = NetBrainRequest.Get("/V3/CMDB/Search").Query("keyword", keyword).Query("limit", limit).Query("index", index);
        return Transport.SendAsync(request, SearchJsonContext.Default.SearchEnvelope,
            static reply => (IReadOnlyList<string>)[.. (reply.SearchResult?.Devices ?? []).Select(d => d.DeviceName).OfType<string>()], cancellationToken);
    }
}
