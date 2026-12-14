// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Net;
using Community.NetBrain.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;

namespace Community.NetBrain;

/// <summary>
/// The verbs of every <see cref="INetBrainClientBuilder"/>, written once (ADR 0009 §5). <c>With…</c> sets one attribute of
/// the client, <c>Use…</c> picks the one component of its kind, <c>Allow…</c> and <c>Skip…</c> relax a safety default, and
/// <c>Configure…</c> and <c>Bind</c> change the options. Each returns the builder it was called on, so the standalone
/// builder's chain still ends in <see cref="NetBrainClientBuilder.Build"/>.
/// </summary>
public static class NetBrainClientBuilderExtensions
{
    extension<TBuilder>(TBuilder builder)
        where TBuilder : INetBrainClientBuilder
    {
        /// <summary>Sets the server.</summary>
        /// <param name="endpoint">The server's address, such as <c>https://netbrain.example.com</c>.</param>
        /// <returns>This builder.</returns>
        public TBuilder WithEndpoint(Uri endpoint)
        {
            ArgumentNullException.ThrowIfNull(endpoint);
            if (!endpoint.IsAbsoluteUri) throw new ArgumentException("The server's address must be absolute, such as https://netbrain.example.com.", nameof(endpoint));
            return builder.Options(o => o.Endpoint = endpoint);
        }

        /// <summary>Sets the server by name or address; a bare host name means <c>https</c>.</summary>
        /// <param name="endpoint">The server, such as <c>netbrain.example.com</c> or <c>https://netbrain.example.com:8443</c>.</param>
        /// <returns>This builder.</returns>
        public TBuilder WithEndpoint(string endpoint)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(endpoint);
            return builder.WithEndpoint(NetBrainClientRegistration.Endpoint(endpoint));
        }

        /// <summary>Signs in as a NetBrain user.</summary>
        /// <param name="userName">The user name.</param>
        /// <param name="password">The password.</param>
        /// <param name="authenticationServer">The external authentication server for an LDAP, AD or TACACS+ user; <see langword="null"/> for a local user.</param>
        /// <returns>This builder.</returns>
        public TBuilder WithLogin(string userName, string password, string? authenticationServer = null) =>
            builder.WithCredential(NetBrainCredential.FromLogin(userName, password, authenticationServer));

        /// <summary>Signs in as the user a <see cref="NetworkCredential"/> names.</summary>
        /// <param name="credential">The user name and password.</param>
        /// <param name="authenticationServer">The external authentication server, or <see langword="null"/> for a local user.</param>
        /// <returns>This builder.</returns>
        public TBuilder WithLogin(NetworkCredential credential, string? authenticationServer = null) =>
            builder.WithCredential(NetBrainCredential.FromLogin(credential, authenticationServer));

        /// <summary>Signs in with a Token User token (R12 and later).</summary>
        /// <param name="token">The token.</param>
        /// <returns>This builder.</returns>
        public TBuilder WithTokenUser(string token) => builder.WithCredential(NetBrainCredential.FromTokenUser(token));

        /// <summary>Signs in with OAuth 2.0 client credentials (R12 and later): no server session to leave behind.</summary>
        /// <param name="clientId">The client id.</param>
        /// <param name="clientSecret">The client secret.</param>
        /// <returns>This builder.</returns>
        public TBuilder WithClientSecret(string clientId, string clientSecret) => builder.WithCredential(NetBrainCredential.FromClientSecret(clientId, clientSecret));

        /// <summary>Signs in with <paramref name="credential"/>.</summary>
        /// <param name="credential">The credential.</param>
        /// <returns>This builder.</returns>
        public TBuilder WithCredential(NetBrainCredential credential)
        {
            ArgumentNullException.ThrowIfNull(credential);
            return builder.Options(o => o.Credential = credential);
        }

        /// <summary>Pins the release family, so the client does not ask the server.</summary>
        /// <param name="version">The family.</param>
        /// <returns>This builder.</returns>
        public TBuilder WithServiceVersion(NetBrainServiceVersion version)
        {
            if (!Enum.IsDefined(version)) throw new ArgumentOutOfRangeException(nameof(version), version, "Not a NetBrain release family.");
            return builder.Options(o => o.ServiceVersion = version);
        }

        /// <summary>Works in a tenant and domain named by their names, looked up once at sign-in.</summary>
        /// <param name="tenantName">The tenant.</param>
        /// <param name="domainName">The domain, or <see langword="null"/> for the tenant alone.</param>
        /// <returns>This builder.</returns>
        public TBuilder WithDomain(string tenantName, string? domainName = null)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(tenantName);
            return builder.Options(o => (o.TenantName, o.TenantId, o.DomainName, o.DomainId) = (tenantName, null, domainName, null));
        }

        /// <summary>Works in a tenant and domain named by their ids.</summary>
        /// <param name="tenantId">The tenant's id.</param>
        /// <param name="domainId">The domain's id, or <see langword="null"/> for the tenant alone.</param>
        /// <returns>This builder.</returns>
        public TBuilder WithDomainId(string tenantId, string? domainId = null)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(tenantId);
            return builder.Options(o => (o.TenantId, o.TenantName, o.DomainId, o.DomainName) = (tenantId, null, domainId, null));
        }

        /// <summary>Sets how long one attempt at a request may take.</summary>
        /// <param name="timeout">The time; 100 seconds by default.</param>
        /// <returns>This builder.</returns>
        public TBuilder WithTimeout(TimeSpan timeout)
        {
            ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(timeout, TimeSpan.Zero);
            return builder.Options(o => o.Timeout = timeout);
        }

        /// <summary>Sets how often a read that failed transiently is tried again; writes are never retried.</summary>
        /// <param name="retries">The count, 0 to 10; 3 by default.</param>
        /// <returns>This builder.</returns>
        public TBuilder WithMaxRetries(int retries)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(retries);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(retries, NetBrainClientOptionsValidator.MostRetries);
            return builder.Options(o => o.MaxRetries = retries);
        }

        /// <summary>Names the calling tool in the User-Agent header.</summary>
        /// <param name="name">The name, such as <c>NightlyInventory</c>.</param>
        /// <returns>This builder.</returns>
        public TBuilder WithApplicationName(string name)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            return builder.Options(o => o.ApplicationName = name);
        }

        /// <summary>
        /// Accepts the server's TLS certificate without validating it: for a lab server with a self-signed certificate only.
        /// The client logs a warning when it is built.
        /// </summary>
        /// <returns>This builder.</returns>
        public TBuilder SkipCertificateCheck() => builder.Options(o => o.SkipCertificateCheck = true);

        /// <summary>Allows a credential over plain <c>http</c> to another machine, which anyone on the path can read.</summary>
        /// <returns>This builder.</returns>
        public TBuilder AllowUnencryptedCredentials() => builder.Options(o => o.AllowUnencryptedCredentials = true);

        /// <summary>
        /// Logs through <paramref name="loggerFactory"/> (category <c>Community.NetBrain</c>). In a host the container's
        /// logging is used without this.
        /// </summary>
        /// <param name="loggerFactory">The factory.</param>
        /// <returns>This builder.</returns>
        public TBuilder UseLogging(ILoggerFactory loggerFactory)
        {
            ArgumentNullException.ThrowIfNull(loggerFactory);
            builder.Services.RemoveAllKeyed<ILoggerFactory>(NetBrainClientRegistration.Key(builder.Name));
            builder.Services.AddKeyedSingleton(NetBrainClientRegistration.Key(builder.Name), loggerFactory);
            return builder;
        }

        /// <summary>
        /// Uses <paramref name="timeProvider"/> for every wait, timeout and timestamp of this client (a test's fake clock).
        /// The standalone builder's retry delays read it too; in a host they read the container's.
        /// </summary>
        /// <param name="timeProvider">The clock.</param>
        /// <returns>This builder.</returns>
        public TBuilder UseTimeProvider(TimeProvider timeProvider)
        {
            ArgumentNullException.ThrowIfNull(timeProvider);
            builder.Services.RemoveAllKeyed<TimeProvider>(NetBrainClientRegistration.Key(builder.Name));
            builder.Services.AddKeyedSingleton(NetBrainClientRegistration.Key(builder.Name), timeProvider);
            if (builder is NetBrainClientBuilder) builder.Services.Replace(ServiceDescriptor.Singleton(timeProvider));
            return builder;
        }

        /// <summary>Changes the options directly; applied in order, after the verbs before it.</summary>
        /// <param name="configure">Changes the options.</param>
        /// <returns>This builder.</returns>
        public TBuilder Configure(Action<NetBrainClientOptions> configure)
        {
            ArgumentNullException.ThrowIfNull(configure);
            return builder.Options(configure);
        }

        /// <summary>
        /// Reads the options from configuration: <c>Endpoint</c>, <c>UserName</c>, <c>Password</c>,
        /// <c>AuthenticationServer</c>, <c>TokenUser</c>, <c>ClientId</c>, <c>ClientSecret</c>, <c>Tenant</c>, <c>Domain</c>,
        /// <c>TenantId</c>, <c>DomainId</c>, <c>ServiceVersion</c> (<c>V8</c>, <c>R11</c>, <c>R12</c>, <c>R13</c>),
        /// <c>Timeout</c> (<c>00:01:40</c> or seconds), <c>MaxRetries</c>, <c>ApplicationName</c>,
        /// <c>SkipCertificateCheck</c> and <c>AllowUnencryptedCredentials</c>. A key that is absent leaves its option as it
        /// was, so verbs after <c>Bind</c> override it.
        /// </summary>
        /// <param name="configuration">The section, such as <c>configuration.GetSection("NetBrain")</c>.</param>
        /// <returns>This builder.</returns>
        /// <exception cref="FormatException">A key's value is not of its kind (reported when the client is built).</exception>
        public TBuilder Bind(IConfiguration configuration)
        {
            ArgumentNullException.ThrowIfNull(configuration);
            return builder.Options(o => NetBrainClientRegistration.Read(configuration, o));
        }

        /// <summary>
        /// Changes the client's <see cref="IHttpClientBuilder"/>: a proxy, a client certificate, a handler of one's own, or
        /// a test's fake server (<c>ConfigurePrimaryHttpMessageHandler</c>).
        /// </summary>
        /// <param name="configure">Changes the HTTP client builder.</param>
        /// <returns>This builder.</returns>
        public TBuilder ConfigureHttpClientBuilder(Action<IHttpClientBuilder> configure)
        {
            ArgumentNullException.ThrowIfNull(configure);
            configure(builder.Services.AddHttpClient(NetBrainClientRegistration.HttpClientName(builder.Name)));
            return builder;
        }

        private TBuilder Options(Action<NetBrainClientOptions> configure)
        {
            builder.Services.Configure(builder.Name, configure);
            return builder;
        }
    }
}
