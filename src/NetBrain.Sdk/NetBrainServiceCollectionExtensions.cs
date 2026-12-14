// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Community.NetBrain;

/// <summary>Registers <see cref="NetBrainClient"/>s in a service collection.</summary>
public static class NetBrainServiceCollectionExtensions
{
    /// <summary>Registers one <see cref="NetBrainClient"/>, built on first use with the container's logging.</summary>
    /// <param name="services">The services.</param>
    /// <param name="configure">Configures the client's builder.</param>
    /// <returns>The services.</returns>
    public static IServiceCollection AddNetBrainClient(this IServiceCollection services, Action<NetBrainClientBuilder> configure)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configure);
        services.AddSingleton(provider => Build(provider, configure));
        return services;
    }

    /// <summary>
    /// Registers a named <see cref="NetBrainClient"/>, resolved as a keyed service (<c>[FromKeyedServices("prod")]</c>),
    /// for an application that talks to several NetBrain servers.
    /// </summary>
    /// <param name="services">The services.</param>
    /// <param name="name">The client's name.</param>
    /// <param name="configure">Configures the client's builder.</param>
    /// <returns>The services.</returns>
    public static IServiceCollection AddNetBrainClient(this IServiceCollection services, string name, Action<NetBrainClientBuilder> configure)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(configure);
        services.AddKeyedSingleton(name, (provider, _) => Build(provider, configure));
        return services;
    }

    /// <summary>
    /// Registers one <see cref="NetBrainClient"/> set up from a configuration section, such as
    /// <c>builder.Configuration.GetSection("NetBrain")</c>; see <see cref="NetBrainClientBuilder.WithConfiguration"/> for its keys.
    /// </summary>
    /// <param name="services">The services.</param>
    /// <param name="configuration">The section.</param>
    /// <param name="configure">Changes the builder after the section is read, or <see langword="null"/>.</param>
    /// <returns>The services.</returns>
    public static IServiceCollection AddNetBrainClient(this IServiceCollection services, IConfiguration configuration, Action<NetBrainClientBuilder>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        return services.AddNetBrainClient(builder =>
        {
            builder.WithConfiguration(configuration);
            configure?.Invoke(builder);
        });
    }

    /// <summary>Registers a named <see cref="NetBrainClient"/>, resolved as a keyed service, set up from a configuration section.</summary>
    /// <param name="services">The services.</param>
    /// <param name="name">The client's name.</param>
    /// <param name="configuration">The section, such as <c>NetBrain:Lab</c>.</param>
    /// <param name="configure">Changes the builder after the section is read, or <see langword="null"/>.</param>
    /// <returns>The services.</returns>
    public static IServiceCollection AddNetBrainClient(this IServiceCollection services, string name, IConfiguration configuration, Action<NetBrainClientBuilder>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        return services.AddNetBrainClient(name, builder =>
        {
            builder.WithConfiguration(configuration);
            configure?.Invoke(builder);
        });
    }

    private static NetBrainClient Build(IServiceProvider provider, Action<NetBrainClientBuilder> configure)
    {
        NetBrainClientBuilder builder = NetBrainClient.CreateBuilder();
        if (provider.GetService<ILoggerFactory>() is { } loggerFactory) builder.UseLogging(loggerFactory);
        if (provider.GetService<TimeProvider>() is { } time) builder.UseTimeProvider(time);
        configure(builder);
        return builder.Build();
    }
}
