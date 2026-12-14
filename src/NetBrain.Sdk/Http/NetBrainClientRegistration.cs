// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Diagnostics.Metrics;
using System.Globalization;
using System.Reflection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Polly;

namespace Community.NetBrain.Http;

/// <summary>
/// Registers a named client in a container and makes it from there (ADR 0009 §5): the options, their validator, the
/// named <see cref="HttpClient"/> with its resilience pipeline, and, in an application's container, the client itself.
/// </summary>
internal static class NetBrainClientRegistration
{
    /// <summary>Adds what a client named <paramref name="name"/> needs; an application's container also gets the client.</summary>
    public static void AddClient(IServiceCollection services, string name, bool standalone)
    {
        OptionsBuilder<NetBrainClientOptions> options = services.AddOptions<NetBrainClientOptions>(name);
        services.TryAddEnumerable(ServiceDescriptor.Singleton<IValidateOptions<NetBrainClientOptions>, NetBrainClientOptionsValidator>());
        if (!standalone) options.ValidateOnStart();
        services.TryAddSingleton(TimeProvider.System);
        IHttpClientBuilder http = services.AddHttpClient(HttpClientName(name))
            .ConfigurePrimaryHttpMessageHandler(provider => PrimaryHandler(OptionsOf(provider, name)))
            .ConfigureHttpClient((provider, client) =>
            {
                // Each attempt's timeout is the resilience pipeline's; the client's own would cut retries short.
                client.Timeout = Timeout.InfiniteTimeSpan;
                client.DefaultRequestHeaders.UserAgent.ParseAdd(UserAgent(OptionsOf(provider, name).ApplicationName));
            })
            .SetHandlerLifetime(Timeout.InfiniteTimeSpan)
            // The factory's own logging writes request headers, and NetBrain's token travels in one.
            .RemoveAllLoggers();
        http.AddResilienceHandler("netbrain", (pipeline, context) =>
        {
            NetBrainClientOptions settings = OptionsOf(context.ServiceProvider, name);
            if (settings.MaxRetries > 0)
            {
                pipeline.AddRetry(new HttpRetryStrategyOptions
                {
                    MaxRetryAttempts = settings.MaxRetries,
                    BackoffType = DelayBackoffType.Exponential,
                    UseJitter = true,
                    Delay = TimeSpan.FromSeconds(1),
                    // A read is retried on a transient failure; a write never is, since it may already have happened.
                    ShouldHandle = args => ValueTask.FromResult(
                        args.Context.GetRequestMessage()?.Method == HttpMethod.Get && HttpClientResiliencePredicates.IsTransient(args.Outcome)),
                });
            }
            pipeline.AddTimeout(settings.Timeout);
        });
        if (standalone) return;
        services.AddKeyedSingleton(name, (provider, _) => new NetBrainClientOwner(Create(provider, name, ownedProvider: null)));
        services.AddKeyedSingleton(name, (provider, key) => provider.GetRequiredKeyedService<NetBrainClientOwner>(key).Client);
        if (name == Microsoft.Extensions.Options.Options.DefaultName) services.TryAddSingleton(provider => provider.GetRequiredKeyedService<NetBrainClient>(name));
    }

    /// <summary>Makes the client named <paramref name="name"/> from <paramref name="provider"/>, validating its options.</summary>
    /// <param name="provider">The container.</param>
    /// <param name="name">The client's name.</param>
    /// <param name="ownedProvider">The standalone builder's container, which the client then disposes; <see langword="null"/> in an application's container.</param>
    public static NetBrainClient Create(IServiceProvider provider, string name, ServiceProvider? ownedProvider)
    {
        NetBrainClientOptions options = OptionsOf(provider, name).Snapshot();
        string key = Key(name);
        ILoggerFactory loggerFactory = provider.GetKeyedService<ILoggerFactory>(key) ?? provider.GetService<ILoggerFactory>() ?? NullLoggerFactory.Instance;
        TimeProvider time = provider.GetKeyedService<TimeProvider>(key) ?? provider.GetService<TimeProvider>() ?? TimeProvider.System;
        HttpClient http = provider.GetRequiredService<IHttpClientFactory>().CreateClient(HttpClientName(name));
        ILogger logger = loggerFactory.CreateLogger("Community.NetBrain");
        NetBrainMetrics metrics = new(provider.GetService<IMeterFactory>());
        NetBrainTransport transport = new(http, options, logger, time, metrics);
        if (options.SkipCertificateCheck) NetBrainLog.CertificateNotValidated(logger, transport.Server);
        return new NetBrainClient(ownedProvider, transport, options, containerOwned: ownedProvider is null);
    }

    /// <summary>The name of a client's <see cref="HttpClient"/>.</summary>
    public static string HttpClientName(string name) => name.Length == 0 ? "Community.NetBrain" : "Community.NetBrain:" + name;

    /// <summary>The key of a client's own logging and clock.</summary>
    public static string Key(string name) => "Community.NetBrain:" + name;

    /// <summary>A server by name or address; a bare host name means <c>https</c>.</summary>
    public static Uri Endpoint(string endpoint) =>
        new(endpoint.Contains("://", StringComparison.Ordinal) ? endpoint : "https://" + endpoint, UriKind.Absolute);

    /// <summary>Reads the documented configuration keys into <paramref name="options"/>; an absent key changes nothing.</summary>
    public static void Read(IConfiguration configuration, NetBrainClientOptions options)
    {
        if (Text(configuration, "Endpoint") is { } endpoint) options.Endpoint = Endpoint(endpoint);
        if (Text(configuration, "UserName") is { } user)
            options.Credential = NetBrainCredential.FromLogin(user, Text(configuration, "Password") ?? string.Empty, Text(configuration, "AuthenticationServer"));
        else if (Text(configuration, "TokenUser") is { } token)
            options.Credential = NetBrainCredential.FromTokenUser(token);
        else if (Text(configuration, "ClientId") is { } clientId)
            options.Credential = NetBrainCredential.FromClientSecret(clientId, Text(configuration, "ClientSecret") ?? string.Empty);
        if (Text(configuration, "Tenant") is { } tenant) (options.TenantName, options.TenantId) = (tenant, null);
        if (Text(configuration, "Domain") is { } domain) (options.DomainName, options.DomainId) = (domain, null);
        if (Text(configuration, "TenantId") is { } tenantId) (options.TenantId, options.TenantName) = (tenantId, null);
        if (Text(configuration, "DomainId") is { } domainId) (options.DomainId, options.DomainName) = (domainId, null);
        if (Text(configuration, "ServiceVersion") is { } family)
            options.ServiceVersion = Enum.TryParse(family, ignoreCase: true, out NetBrainServiceVersion version) && Enum.IsDefined(version)
                ? version : throw Invalid("ServiceVersion", family, "V8, R11, R12 or R13");
        if (Text(configuration, "Timeout") is { } timeout)
            options.Timeout = NetBrainValues.Duration(timeout) ?? throw Invalid("Timeout", timeout, "a duration, such as 00:01:40, or a number of seconds");
        if (Text(configuration, "MaxRetries") is { } retries)
            options.MaxRetries = int.TryParse(retries, NumberStyles.None, CultureInfo.InvariantCulture, out int count) ? count : throw Invalid("MaxRetries", retries, "a whole number");
        if (Text(configuration, "ApplicationName") is { } application) options.ApplicationName = application;
        if (Text(configuration, "SkipCertificateCheck") is { } skip) options.SkipCertificateCheck = Flag("SkipCertificateCheck", skip);
        if (Text(configuration, "AllowUnencryptedCredentials") is { } allow) options.AllowUnencryptedCredentials = Flag("AllowUnencryptedCredentials", allow);
    }

    private static NetBrainClientOptions OptionsOf(IServiceProvider provider, string name) =>
        provider.GetRequiredService<IOptionsMonitor<NetBrainClientOptions>>().Get(name);

    private static string? Text(IConfiguration configuration, string key) => configuration[key] is { Length: > 0 } value ? value.Trim() : null;

    private static bool Flag(string key, string value) =>
        bool.TryParse(value, out bool flag) ? flag : throw Invalid(key, value, "true or false");

    private static FormatException Invalid(string key, string value, string expected) =>
        new("The NetBrain setting '" + key + "' is '" + value + "', which is not " + expected + ".");

    [System.Diagnostics.CodeAnalysis.SuppressMessage("Security", "CA5359:Do not disable certificate validation",
        Justification = "Only when the caller asked for it with SkipCertificateCheck, for a lab server; the client logs a warning (event 1007).")]
    private static SocketsHttpHandler PrimaryHandler(NetBrainClientOptions options)
    {
        SocketsHttpHandler handler = new()
        {
            PooledConnectionLifetime = TimeSpan.FromMinutes(5),
            PooledConnectionIdleTimeout = TimeSpan.FromMinutes(2),
            AllowAutoRedirect = false,
        };
        if (options.SkipCertificateCheck) handler.SslOptions.RemoteCertificateValidationCallback = static (_, _, _, _) => true;
        return handler;
    }

    private static string UserAgent(string? application)
    {
        string version = typeof(NetBrainClientRegistration).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion.Split('+')[0] ?? "0.0.0";
        return "Community.NetBrain/" + version + (application is null ? string.Empty : " " + application.Replace(' ', '-'));
    }
}
