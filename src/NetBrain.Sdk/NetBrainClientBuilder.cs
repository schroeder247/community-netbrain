// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Net;
using System.Reflection;
using Community.NetBrain.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Polly;

namespace Community.NetBrain;

/// <summary>Builds a <see cref="NetBrainClient"/> fluently: where the server is, how to sign in, and how to behave.</summary>
public sealed class NetBrainClientBuilder
{
    private const string HttpClientName = "Community.NetBrain";
    private readonly NetBrainClientOptions _options = new();
    private readonly List<Action<IHttpClientBuilder>> _http = [];
    private ILoggerFactory? _loggerFactory;
    private TimeProvider? _time;

    internal NetBrainClientBuilder()
    {
    }

    /// <summary>Sets the server.</summary>
    /// <param name="endpoint">The server's address, such as <c>https://netbrain.example.com</c>.</param>
    /// <returns>This builder.</returns>
    public NetBrainClientBuilder WithEndpoint(Uri endpoint)
    {
        ArgumentNullException.ThrowIfNull(endpoint);
        if (!endpoint.IsAbsoluteUri) throw new ArgumentException("The server's address must be absolute, such as https://netbrain.example.com.", nameof(endpoint));
        _options.Endpoint = endpoint;
        return this;
    }

    /// <summary>Sets the server by name or address; a bare host name means <c>https</c>.</summary>
    /// <param name="endpoint">The server, such as <c>netbrain.example.com</c> or <c>https://netbrain.example.com:8443</c>.</param>
    /// <returns>This builder.</returns>
    public NetBrainClientBuilder WithEndpoint(string endpoint)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(endpoint);
        return WithEndpoint(new Uri(endpoint.Contains("://", StringComparison.Ordinal) ? endpoint : "https://" + endpoint));
    }

    /// <summary>Signs in as a NetBrain user.</summary>
    /// <param name="userName">The user name.</param>
    /// <param name="password">The password.</param>
    /// <param name="authenticationServer">The external authentication server for an LDAP, AD or TACACS+ user; <see langword="null"/> for a local user.</param>
    /// <returns>This builder.</returns>
    public NetBrainClientBuilder WithLogin(string userName, string password, string? authenticationServer = null) =>
        WithCredential(NetBrainCredential.FromLogin(userName, password, authenticationServer));

    /// <summary>Signs in as the user a <see cref="NetworkCredential"/> names.</summary>
    /// <param name="credential">The user name and password.</param>
    /// <param name="authenticationServer">The external authentication server, or <see langword="null"/> for a local user.</param>
    /// <returns>This builder.</returns>
    public NetBrainClientBuilder WithLogin(NetworkCredential credential, string? authenticationServer = null) =>
        WithCredential(NetBrainCredential.FromLogin(credential, authenticationServer));

    /// <summary>Signs in with a Token User token (R12 and later).</summary>
    /// <param name="token">The token.</param>
    /// <returns>This builder.</returns>
    public NetBrainClientBuilder WithTokenUser(string token) => WithCredential(NetBrainCredential.FromTokenUser(token));

    /// <summary>Signs in with OAuth 2.0 client credentials (R12 and later): no server session to leave behind.</summary>
    /// <param name="clientId">The client id.</param>
    /// <param name="clientSecret">The client secret.</param>
    /// <returns>This builder.</returns>
    public NetBrainClientBuilder WithClientSecret(string clientId, string clientSecret) => WithCredential(NetBrainCredential.FromClientSecret(clientId, clientSecret));

    /// <summary>Signs in with <paramref name="credential"/>.</summary>
    /// <param name="credential">The credential.</param>
    /// <returns>This builder.</returns>
    public NetBrainClientBuilder WithCredential(NetBrainCredential credential)
    {
        ArgumentNullException.ThrowIfNull(credential);
        _options.Credential = credential;
        return this;
    }

    /// <summary>Pins the release family, so the client does not ask the server.</summary>
    /// <param name="version">The family.</param>
    /// <returns>This builder.</returns>
    public NetBrainClientBuilder WithServiceVersion(NetBrainServiceVersion version)
    {
        if (!Enum.IsDefined(version)) throw new ArgumentOutOfRangeException(nameof(version), version, "Not a NetBrain release family.");
        _options.ServiceVersion = version;
        return this;
    }

    /// <summary>Works in a tenant and domain named by their names, looked up once at sign-in.</summary>
    /// <param name="tenantName">The tenant.</param>
    /// <param name="domainName">The domain, or <see langword="null"/> for the tenant alone.</param>
    /// <returns>This builder.</returns>
    public NetBrainClientBuilder WithDomain(string tenantName, string? domainName = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(tenantName);
        (_options.TenantName, _options.TenantId, _options.DomainName, _options.DomainId) = (tenantName, null, domainName, null);
        return this;
    }

    /// <summary>Works in a tenant and domain named by their ids.</summary>
    /// <param name="tenantId">The tenant's id.</param>
    /// <param name="domainId">The domain's id, or <see langword="null"/> for the tenant alone.</param>
    /// <returns>This builder.</returns>
    public NetBrainClientBuilder WithDomainId(string tenantId, string? domainId = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(tenantId);
        (_options.TenantId, _options.TenantName, _options.DomainId, _options.DomainName) = (tenantId, null, domainId, null);
        return this;
    }

    /// <summary>Sets how long one attempt at a request may take.</summary>
    /// <param name="timeout">The time; 100 seconds by default.</param>
    /// <returns>This builder.</returns>
    public NetBrainClientBuilder WithTimeout(TimeSpan timeout)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(timeout, TimeSpan.Zero);
        _options.Timeout = timeout;
        return this;
    }

    /// <summary>
    /// Sets whether a call the server's release does not document is refused before it is sent; on by default. Turn it
    /// off for a server running a hotfix that serves calls its release's documentation does not have yet.
    /// </summary>
    /// <param name="enabled"><see langword="false"/> to send every call and let NetBrain answer.</param>
    /// <returns>This builder.</returns>
    public NetBrainClientBuilder WithReleaseCheck(bool enabled = true)
    {
        _options.CheckRelease = enabled;
        return this;
    }

    /// <summary>Sets how often a read that failed transiently is tried again; writes are never retried.</summary>
    /// <param name="retries">The count, 0 to 10; 3 by default.</param>
    /// <returns>This builder.</returns>
    public NetBrainClientBuilder WithMaxRetries(int retries)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(retries);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(retries, 10);
        _options.MaxRetries = retries;
        return this;
    }

    /// <summary>Names the calling tool in the User-Agent header.</summary>
    /// <param name="name">The name, such as <c>NightlyInventory</c>.</param>
    /// <returns>This builder.</returns>
    public NetBrainClientBuilder WithApplicationName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        _options.ApplicationName = name;
        return this;
    }

    /// <summary>
    /// Accepts the server's TLS certificate without validating it: for a lab server with a self-signed certificate only.
    /// The client logs a warning when it is built.
    /// </summary>
    /// <returns>This builder.</returns>
    public NetBrainClientBuilder SkipCertificateCheck()
    {
        _options.SkipCertificateCheck = true;
        return this;
    }

    /// <summary>Allows a credential over plain <c>http</c> to another machine, which anyone on the path can read.</summary>
    /// <returns>This builder.</returns>
    public NetBrainClientBuilder AllowUnencryptedCredentials()
    {
        _options.AllowUnencryptedCredentials = true;
        return this;
    }

    /// <summary>Logs through <paramref name="loggerFactory"/> (category <c>Community.NetBrain</c>).</summary>
    /// <param name="loggerFactory">The factory.</param>
    /// <returns>This builder.</returns>
    public NetBrainClientBuilder UseLogging(ILoggerFactory loggerFactory)
    {
        ArgumentNullException.ThrowIfNull(loggerFactory);
        _loggerFactory = loggerFactory;
        return this;
    }

    /// <summary>Uses <paramref name="timeProvider"/> for every wait, timeout and timestamp (a test's fake clock).</summary>
    /// <param name="timeProvider">The clock.</param>
    /// <returns>This builder.</returns>
    public NetBrainClientBuilder UseTimeProvider(TimeProvider timeProvider)
    {
        ArgumentNullException.ThrowIfNull(timeProvider);
        _time = timeProvider;
        return this;
    }

    /// <summary>Changes the options directly.</summary>
    /// <param name="configure">Changes the options.</param>
    /// <returns>This builder.</returns>
    public NetBrainClientBuilder Configure(Action<NetBrainClientOptions> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);
        configure(_options);
        return this;
    }

    /// <summary>
    /// Changes the client's <see cref="IHttpClientBuilder"/>: a proxy, a client certificate, a handler of one's own, or
    /// a test's fake server (<c>ConfigurePrimaryHttpMessageHandler</c>).
    /// </summary>
    /// <param name="configure">Changes the HTTP client builder.</param>
    /// <returns>This builder.</returns>
    public NetBrainClientBuilder ConfigureHttpClientBuilder(Action<IHttpClientBuilder> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);
        _http.Add(configure);
        return this;
    }

    /// <summary>Builds the client. Nothing is sent until the first call.</summary>
    /// <returns>The client.</returns>
    /// <exception cref="InvalidOperationException">The server or the credential is missing, or the credential would travel unencrypted.</exception>
    public NetBrainClient Build()
    {
        NetBrainClientOptions options = Validated();
        ILoggerFactory loggerFactory = _loggerFactory ?? NullLoggerFactory.Instance;
        ServiceCollection services = new();
        // The resilience pipeline's retry delays and per-attempt timeout read this clock, as every other wait does.
        services.AddSingleton(_time ?? TimeProvider.System);
        IHttpClientBuilder http = services.AddHttpClient(HttpClientName)
            .ConfigurePrimaryHttpMessageHandler(() => PrimaryHandler(options))
            .ConfigureHttpClient(client =>
            {
                // Each attempt's timeout is the resilience pipeline's; the client's own would cut retries short.
                client.Timeout = Timeout.InfiniteTimeSpan;
                client.DefaultRequestHeaders.UserAgent.ParseAdd(UserAgent(options.ApplicationName));
            })
            .SetHandlerLifetime(Timeout.InfiniteTimeSpan)
            // The factory's own logging writes request headers, and NetBrain's token travels in one.
            .RemoveAllLoggers();
        http.AddResilienceHandler("netbrain", pipeline =>
        {
            if (options.MaxRetries > 0)
            {
                pipeline.AddRetry(new HttpRetryStrategyOptions
                {
                    MaxRetryAttempts = options.MaxRetries,
                    BackoffType = DelayBackoffType.Exponential,
                    UseJitter = true,
                    Delay = TimeSpan.FromSeconds(1),
                    // A read is retried on a transient failure; a write never is, since it may already have happened.
                    ShouldHandle = args => ValueTask.FromResult(
                        args.Context.GetRequestMessage()?.Method == HttpMethod.Get && HttpClientResiliencePredicates.IsTransient(args.Outcome)),
                });
            }
            pipeline.AddTimeout(options.Timeout);
        });
        foreach (Action<IHttpClientBuilder> configure in _http) configure(http);
        ServiceProvider provider = services.BuildServiceProvider();
        try
        {
            HttpClient client = provider.GetRequiredService<IHttpClientFactory>().CreateClient(HttpClientName);
            ILogger logger = loggerFactory.CreateLogger("Community.NetBrain");
            NetBrainTransport transport = new(client, options, logger, _time ?? TimeProvider.System);
            if (options.SkipCertificateCheck) NetBrainLog.CertificateNotValidated(logger, transport.Server);
            return new NetBrainClient(provider, transport, options);
        }
        catch
        {
            provider.Dispose();
            throw;
        }
    }

    private NetBrainClientOptions Validated()
    {
        Uri endpoint = _options.Endpoint ?? throw new InvalidOperationException("Name the NetBrain server with WithEndpoint.");
        NetBrainCredential credential = _options.Credential
            ?? throw new InvalidOperationException("Say how to sign in with WithLogin, WithTokenUser or WithClientSecret.");
        if (endpoint.Scheme != Uri.UriSchemeHttps && !endpoint.IsLoopback && !_options.AllowUnencryptedCredentials)
            throw new InvalidOperationException("The credential would travel unencrypted to " + endpoint.Host
                + "; use https, or call AllowUnencryptedCredentials to accept that.");
        return new NetBrainClientOptions
        {
            Endpoint = endpoint,
            Credential = credential,
            ServiceVersion = _options.ServiceVersion,
            TenantId = _options.TenantId,
            TenantName = _options.TenantName,
            DomainId = _options.DomainId,
            DomainName = _options.DomainName,
            SkipCertificateCheck = _options.SkipCertificateCheck,
            AllowUnencryptedCredentials = _options.AllowUnencryptedCredentials,
            Timeout = _options.Timeout,
            MaxRetries = _options.MaxRetries,
            CheckRelease = _options.CheckRelease,
            ApplicationName = _options.ApplicationName,
        };
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("Security", "CA5359:Do not disable certificate validation",
        Justification = "Only when the caller asked for it with SkipCertificateCheck, for a lab server; Build logs a warning (event 1007).")]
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
        string version = typeof(NetBrainClientBuilder).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion.Split('+')[0] ?? "0.0.0";
        return "Community.NetBrain/" + version + (application is null ? string.Empty : " " + application.Replace(' ', '-'));
    }
}
