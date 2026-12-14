// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Community.NetBrain;

/// <summary>Registers NetBrain clients in an application's container (ADR 0009 §5).</summary>
public static class NetBrainServiceCollectionExtensions
{
    /// <summary>
    /// Registers a client and answers its builder, whose verbs set it up. The client is a singleton, keyed by
    /// <paramref name="name"/> (and also unkeyed when the name is the default), made from the container's
    /// <see cref="IHttpClientFactory"/>, logging, <see cref="TimeProvider"/> and metrics, and ended when the container is
    /// disposed. Its options are validated when the host starts.
    /// </summary>
    /// <example>
    /// <code>
    /// builder.Services.AddNetBrainClient("prod")
    ///     .Bind(builder.Configuration.GetSection("NetBrain:Prod"))
    ///     .WithApplicationName("Inventory");
    /// NetBrainClient prod = provider.GetRequiredKeyedService&lt;NetBrainClient&gt;("prod");
    /// </code>
    /// </example>
    /// <param name="services">The container's services.</param>
    /// <param name="name">The client's name, or <see langword="null"/> for the default client.</param>
    /// <returns>The client's builder.</returns>
    public static INetBrainClientBuilder AddNetBrainClient(this IServiceCollection services, string? name = null)
    {
        ArgumentNullException.ThrowIfNull(services);
        string key = name ?? Options.DefaultName;
        if (name is not null) ArgumentException.ThrowIfNullOrWhiteSpace(name);
        NetBrainClientRegistration.AddClient(services, key, standalone: false);
        return new Builder(key, services);
    }

    private sealed class Builder(string name, IServiceCollection services) : INetBrainClientBuilder
    {
        public string Name { get; } = name;

        public IServiceCollection Services { get; } = services;
    }
}
