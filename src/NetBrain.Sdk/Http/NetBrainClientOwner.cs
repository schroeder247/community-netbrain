// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Http;

/// <summary>
/// Holds a client an application's container made, and ends it when the container is disposed. A caller's own
/// <c>Dispose</c> of that client leaves it running, as disposing an <see cref="HttpClient"/> from
/// <see cref="IHttpClientFactory"/> leaves its handler (ADR 0009 §5).
/// </summary>
internal sealed class NetBrainClientOwner(NetBrainClient client) : IAsyncDisposable, IDisposable
{
    public NetBrainClient Client { get; } = client;

    public ValueTask DisposeAsync() => Client.ReleaseAsync();

    public void Dispose() => Client.Release();
}
