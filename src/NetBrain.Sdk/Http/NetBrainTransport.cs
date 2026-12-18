// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Globalization;
#if !NET11_0_OR_GREATER
// .NET 11 brings this namespace in through the SDK's implicit usings.
using System.Net.Http.Json;
#endif
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Community.NetBrain.Catalog;
using Community.NetBrain.Http.Wire;
using Community.NetBrain.Tenants;
using Microsoft.Extensions.Logging;

namespace Community.NetBrain.Http;

/// <summary>
/// Sends NetBrain calls for one client: signs in on first need (one sign-in however many callers wait), applies the
/// working tenant and domain before any caller gets the token, signs in again once when NetBrain ends the session, and
/// turns every reply's envelope into its result or a <see cref="NetBrainApiException"/>.
/// </summary>
internal sealed class NetBrainTransport
{
    private const string TokenHeader = "token";

    private readonly HttpClient _http;
    private readonly NetBrainCredential _credential;
    private readonly ILogger _logger;
    private readonly TimeProvider _time;
    private readonly Uri _apiBase;
    private readonly Uri _oauthUri;
    private readonly string _server;
    private readonly Lock _gate = new();

    // The working domain: ids once known; names until then (resolved at the first sign-in, then kept as ids).
    private string? _tenantId;
    private string? _tenantName;
    private string? _domainId;
    private string? _domainName;

    private readonly bool _checkRelease;
    private readonly ConcurrentDictionary<(string Method, string Template), int?> _firstDocumented = new();
    private Session? _current;
    private Task<Session>? _pending;

    public NetBrainTransport(HttpClient http, NetBrainClientOptions options, ILogger logger, TimeProvider time)
    {
        ArgumentNullException.ThrowIfNull(http);
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(options.Endpoint);
        ArgumentNullException.ThrowIfNull(options.Credential);
        _http = http;
        _credential = options.Credential;
        _logger = logger;
        _time = time;
        (_apiBase, _oauthUri) = Bases(options.Endpoint);
        _server = options.Endpoint.GetLeftPart(UriPartial.Authority);
        _tenantId = options.TenantId;
        _tenantName = options.TenantName;
        _domainId = options.DomainId;
        _domainName = options.DomainName;
        _checkRelease = options.CheckRelease;
    }

    /// <summary>
    /// Gets or sets the version the server reported, which calls are checked against; <see langword="null"/> when the
    /// family was pinned or the server does not say.
    /// </summary>
    public NetBrainProductVersion? ServerVersion { get; set; }

    /// <summary>
    /// Refuses <paramref name="request"/> when the server's release is older than every release that documents its
    /// endpoint. A call the catalog does not know, or a server whose release is unknown, is let through.
    /// </summary>
    private void CheckRelease(NetBrainRequest request)
    {
        if (!_checkRelease || ServerVersion is not { } version) return;
        int? server = NetBrainProductVersion.ReleaseKey(version.ProductVersion) ?? NetBrainProductVersion.ReleaseKey(version.SoftwareVersion);
        if (server is null) return;
        int? first = _firstDocumented.GetOrAdd((request.Method.Method, request.Template), static key =>
        {
            NetBrainEndpoint? endpoint = NetBrainEndpointCatalog.Default.Find(new HttpMethod(key.Method), key.Template);
            return endpoint is null ? null : endpoint.DocVersions.Select(NetBrainProductVersion.ReleaseKey).Min();
        });
        if (first is null || first <= server) return;
        NetBrainEndpoint documented = NetBrainEndpointCatalog.Default.Find(request.Method, request.Template)!;
        string since = documented.DocVersions.First(v => NetBrainProductVersion.ReleaseKey(v) == first);
        NetBrainLog.ReleaseRefused(_logger, request.Method.Method, request.Template, since, version.ProductVersion);
        throw NetBrainApiException.NotSupported(request.Method.Method, request.Template,
            "NetBrain documents " + request.Method.Method + " " + documented.Path + " ('" + documented.Name + "') from " + since + "; " + _server
            + " runs " + version.ProductVersion + " (" + (version.Release ?? "an older release") + "). Nothing was sent. If the server serves it anyway, build the client with WithReleaseCheck(false).");
    }

    /// <summary>Gets the server, scheme and authority only, as logs name it.</summary>
    public string Server => _server;

    /// <summary>Gets the clock every wait and timestamp uses.</summary>
    public TimeProvider Time => _time;

    /// <summary>Gets the SDK's logger.</summary>
    public ILogger Logger => _logger;

    /// <summary>Answers the API base (<c>…/ServicesAPI/API/</c>) and the OAuth token endpoint for a server address.</summary>
    internal static (Uri Api, Uri OAuth) Bases(Uri endpoint)
    {
        string root = endpoint.GetLeftPart(UriPartial.Path).TrimEnd('/');
        int cut = root.IndexOf("/ServicesAPI", StringComparison.OrdinalIgnoreCase);
        if (cut >= 0) root = root[..cut];
        return (new Uri(root + "/ServicesAPI/API/"), new Uri(root + "/ServicesAPI/auth/oauth2/token"));
    }

    /// <summary>
    /// Sends <paramref name="request"/> and hands its envelope to <paramref name="select"/>: the one generic unwrap every
    /// typed call goes through.
    /// </summary>
    public async Task<TResult> SendAsync<TEnvelope, TResult>(NetBrainRequest request, JsonTypeInfo<TEnvelope> envelope,
        Func<TEnvelope, TResult> select, CancellationToken cancellationToken)
        where TEnvelope : NetBrainEnvelope
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(envelope);
        ArgumentNullException.ThrowIfNull(select);
        TEnvelope reply = await SendAuthenticatedAsync(request, (r, token, ct) => SendOnceAsync(r, token, envelope, ct), cancellationToken).ConfigureAwait(false);
        return select(reply);
    }

    /// <summary>Sends <paramref name="request"/> for its outcome alone.</summary>
    public Task SendAsync(NetBrainRequest request, CancellationToken cancellationToken) =>
        SendAsync(request, NetBrainJsonContext.Default.NetBrainEnvelope, static _ => true, cancellationToken);

    /// <summary>Sends <paramref name="request"/> and answers the reply's whole JSON, after its status code is checked.</summary>
    public Task<JsonElement> SendRawAsync(NetBrainRequest request, CancellationToken cancellationToken) =>
        SendAuthenticatedAsync(request, (r, token, ct) => SendRawOnceAsync(r, token, [], ct), cancellationToken);

    /// <summary>
    /// Sends <paramref name="request"/> and answers the reply's whole JSON, reading the status codes in
    /// <paramref name="accepted"/> as answers too, such as a call's partial success; any other code is still a refusal.
    /// </summary>
    public Task<JsonElement> SendRawAsync(NetBrainRequest request, IReadOnlyCollection<int> accepted, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(accepted);
        return SendAuthenticatedAsync(request, (r, token, ct) => SendRawOnceAsync(r, token, accepted, ct), cancellationToken);
    }

    /// <summary>
    /// Sends a call whose reply NetBrain's examples give with status code 0 as well as 790200, and reads it as
    /// <typeparamref name="TEnvelope"/>; any other status code is still a refusal (docs/upstream-defects.md, NB-API-063).
    /// </summary>
    public async Task<TEnvelope> SendLenientAsync<TEnvelope>(NetBrainRequest request, JsonTypeInfo<TEnvelope> envelope, CancellationToken cancellationToken)
        where TEnvelope : NetBrainEnvelope
    {
        JsonElement reply = await SendRawAsync(request, cancellationToken).ConfigureAwait(false);
        return reply.Deserialize(envelope) ?? throw new InvalidDataException("NetBrain answered " + request.Method.Method + " " + request.Template + " with an empty body.");
    }

    /// <summary>
    /// Sends <paramref name="request"/> and copies the file NetBrain answers, as it arrives, to <paramref name="destination"/>.
    /// A JSON reply carrying a status code other than 0 or 790200 is a refusal, and nothing is written.
    /// </summary>
    /// <returns>The file name the reply's <c>Content-Disposition</c> gives, without any folder, or <see langword="null"/>.</returns>
    public Task<string?> DownloadAsync(NetBrainRequest request, Stream destination, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(destination);
        return SendAuthenticatedAsync(request, (r, token, ct) => DownloadOnceAsync(r, token, destination, ct), cancellationToken);
    }

    /// <summary>Changes the working tenant and domain: on the current session now, and on every later sign-in.</summary>
    public async Task SetWorkingDomainAsync(string tenantId, string? domainId, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(tenantId);
        lock (_gate)
        {
            _tenantId = tenantId;
            _tenantName = null;
            _domainId = domainId;
            _domainName = null;
        }
        Session session = await GetSessionAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            await ApplyDomainAsync(session.Token, cancellationToken).ConfigureAwait(false);
        }
        catch (NetBrainApiException refusal) when (refusal.Kind == NetBrainApiErrorKind.InvalidToken && _credential.CanRenew)
        {
            // The session ended on the server; the new sign-in applies the working domain set above.
            NetBrainLog.SessionEnded(_logger, _server, refusal.StatusCode);
            Forget(session);
            await GetSessionAsync(cancellationToken).ConfigureAwait(false);
        }
    }

    /// <summary>Ends the server session of a login credential; the next call signs in again.</summary>
    public async Task SignOutAsync(CancellationToken cancellationToken)
    {
        Session? session;
        lock (_gate)
        {
            session = _current;
            _current = null;
        }
        if (session is null || _credential is not NetBrainLoginCredential) return;
        await EndSessionAsync(session.Token, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Ends a login session; a failure is logged, not thrown, so signing out never fails a dispose.</summary>
    private async Task EndSessionAsync(string token, CancellationToken cancellationToken)
    {
        try
        {
            await SendOnceAsync(NetBrainRequest.Delete("/V1/Session"), token, NetBrainJsonContext.Default.NetBrainEnvelope, cancellationToken).ConfigureAwait(false);
            NetBrainLog.SignedOut(_logger, _server);
        }
        catch (Exception failure) when (failure is NetBrainApiException or HttpRequestException or TimeoutException or JsonException or InvalidDataException)
        {
            NetBrainLog.SignOutFailed(_logger, _server, failure.Message);
        }
    }

    private async Task<T> SendAuthenticatedAsync<T>(NetBrainRequest request, Func<NetBrainRequest, string, CancellationToken, Task<T>> send, CancellationToken cancellationToken)
    {
        CheckRelease(request);
        Session session = await GetSessionAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            return await send(request, session.Token, cancellationToken).ConfigureAwait(false);
        }
        catch (NetBrainApiException refusal) when (refusal.Kind == NetBrainApiErrorKind.InvalidToken && _credential.CanRenew)
        {
            // The session ended on the server (timeout, restart, an administrator). Sign in once more and send again; a
            // second refusal is the caller's.
            NetBrainLog.SessionEnded(_logger, _server, refusal.StatusCode);
            Forget(session);
            session = await GetSessionAsync(cancellationToken).ConfigureAwait(false);
            return await send(request, session.Token, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task<Session> GetSessionAsync(CancellationToken cancellationToken)
    {
        Task<Session> pending;
        TaskCompletionSource<Session>? source = null;
        lock (_gate)
        {
            if (_current is { } current && (current.ExpiresAt is not { } expires || _time.GetUtcNow() < expires)) return current;
            if (_pending is null)
            {
                source = new TaskCompletionSource<Session>(TaskCreationOptions.RunContinuationsAsynchronously);
                _pending = source.Task;
            }
            pending = _pending;
        }
        // The caller that starts the sign-in waits for it like every other caller: on its own token. The sign-in itself
        // is not cancelled by one caller giving up, so the callers still waiting are not failed by it.
        if (source is not null) await CompleteSignInAsync(source).WaitAsync(cancellationToken).ConfigureAwait(false);
        return await pending.WaitAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task CompleteSignInAsync(TaskCompletionSource<Session> source)
    {
        Task<Session> attempt = SignInAsync(CancellationToken.None);
        await ((Task)attempt).ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
        Session? session = attempt.IsCompletedSuccessfully ? await attempt.ConfigureAwait(false) : null;
        lock (_gate)
        {
            if (session is not null) _current = session;
            _pending = null;
        }
        source.TrySetFromTask(attempt);
    }

    private void Forget(Session session)
    {
        lock (_gate)
        {
            if (ReferenceEquals(_current, session)) _current = null;
        }
    }

    private async Task<Session> SignInAsync(CancellationToken cancellationToken)
    {
        Session session = _credential switch
        {
            NetBrainLoginCredential login => await LogInAsync(login, cancellationToken).ConfigureAwait(false),
            NetBrainTokenUserCredential tokenUser => new Session(tokenUser.Token, null),
            NetBrainClientSecretCredential client => await RequestOAuthTokenAsync(client, cancellationToken).ConfigureAwait(false),
            _ => throw new NotSupportedException("The credential type " + _credential.GetType().Name + " is not one this SDK signs in with."),
        };
        NetBrainLog.SignedIn(_logger, _server, _credential.Kind);
        try
        {
            await ApplyDomainAsync(session.Token, cancellationToken).ConfigureAwait(false);
        }
        catch when (_credential is NetBrainLoginCredential)
        {
            // The session is never handed out, so nothing else would end it: a wrong tenant or domain would leave one
            // open on the server at every call.
            await EndSessionAsync(session.Token, CancellationToken.None).ConfigureAwait(false);
            throw;
        }
        return session;
    }

    private async Task<Session> LogInAsync(NetBrainLoginCredential login, CancellationToken cancellationToken)
    {
        NetBrainRequest request = NetBrainRequest.Post("/V1/Session")
            .Body(new LoginRequest(login.UserName, login.Password, login.AuthenticationServer), NetBrainJsonContext.Default.LoginRequest);
        LoginEnvelope reply = await SendOnceAsync(request, null, NetBrainJsonContext.Default.LoginEnvelope, cancellationToken).ConfigureAwait(false);
        return string.IsNullOrEmpty(reply.Token)
            ? throw new InvalidDataException("NetBrain accepted the login but sent no token.")
            : new Session(reply.Token, null);
    }

    private async Task<Session> RequestOAuthTokenAsync(NetBrainClientSecretCredential client, CancellationToken cancellationToken)
    {
        // NetBrain's token endpoint takes a form, not JSON (its R12 documentation), and sits outside /ServicesAPI/API.
        using HttpRequestMessage message = new(HttpMethod.Post, _oauthUri);
        message.Content = new FormUrlEncodedContent(
        [
            new("grant_type", "client_credentials"),
            new("client_id", client.ClientId),
            new("client_secret", client.ClientSecret),
        ]);
        message.Headers.Accept.ParseAdd("application/json");
        using HttpResponseMessage response = await SendHttpAsync(message, HttpCompletionOption.ResponseContentRead, cancellationToken).ConfigureAwait(false);
        if (!response.IsSuccessStatusCode)
            throw NetBrainApiException.Refused(0, response.ReasonPhrase, (int)response.StatusCode, "POST", "/ServicesAPI/auth/oauth2/token");
        OAuthTokenReply? reply = await response.Content.ReadFromJsonAsync(NetBrainJsonContext.Default.OAuthTokenReply, cancellationToken).ConfigureAwait(false);
        if (string.IsNullOrEmpty(reply?.AccessToken)) throw new InvalidDataException("NetBrain's token endpoint sent no access token.");
        // Renew a minute early, so a call in flight never carries a token that expires on the way.
        DateTimeOffset? expires = reply.ExpiresIn is > 60 and { } seconds ? _time.GetUtcNow().AddSeconds(seconds - 60) : null;
        return new Session(reply.AccessToken, expires);
    }

    private async Task ApplyDomainAsync(string token, CancellationToken cancellationToken)
    {
        string? tenantId, tenantName, domainId, domainName;
        lock (_gate)
        {
            (tenantId, tenantName, domainId, domainName) = (_tenantId, _tenantName, _domainId, _domainName);
        }
        if (tenantId is null && tenantName is null) return;
        tenantId ??= await FindTenantAsync(token, tenantName!, cancellationToken).ConfigureAwait(false);
        if (domainId is null && domainName is not null) domainId = await FindDomainAsync(token, tenantId, domainName, cancellationToken).ConfigureAwait(false);
        lock (_gate)
        {
            // Keep the ids, so a later sign-in does not look the names up again.
            if (_tenantName is not null && string.Equals(_tenantName, tenantName, StringComparison.Ordinal))
            {
                _tenantId = tenantId;
                _tenantName = null;
            }
            if (_domainName is not null && string.Equals(_domainName, domainName, StringComparison.Ordinal))
            {
                _domainId = domainId;
                _domainName = null;
            }
        }
        NetBrainRequest request = NetBrainRequest.Put("/V1/Session/CurrentDomain")
            .Body(new CurrentDomainRequest(tenantId, domainId), NetBrainJsonContext.Default.CurrentDomainRequest);
        await SendOnceAsync(request, token, NetBrainJsonContext.Default.NetBrainEnvelope, cancellationToken).ConfigureAwait(false);
        NetBrainLog.WorkingDomain(_logger, tenantId, domainId);
    }

    private async Task<string> FindTenantAsync(string token, string name, CancellationToken cancellationToken)
    {
        TenantsEnvelope reply = await SendOnceAsync(NetBrainRequest.Get("/V1/CMDB/Tenants"), token, NetBrainJsonContext.Default.TenantsEnvelope, cancellationToken).ConfigureAwait(false);
        List<NetBrainTenant> tenants = reply.Tenants ?? [];
        return (tenants.Find(t => string.Equals(t.Id, name, StringComparison.Ordinal)) ?? tenants.Find(t => string.Equals(t.Name, name, StringComparison.OrdinalIgnoreCase)))?.Id
            ?? throw new NetBrainApiException(NetBrainApiErrorKind.NotFound, "NetBrain lists no tenant named '" + name + "' for this user; it lists: "
                + string.Join(", ", tenants.Select(t => t.Name)) + ".");
    }

    private async Task<string> FindDomainAsync(string token, string tenantId, string name, CancellationToken cancellationToken)
    {
        DomainsEnvelope reply = await SendOnceAsync(NetBrainRequest.Get("/V1/CMDB/Domains").Query("tenantId", tenantId), token, NetBrainJsonContext.Default.DomainsEnvelope, cancellationToken).ConfigureAwait(false);
        List<NetBrainDomain> domains = reply.Domains ?? [];
        return (domains.Find(d => string.Equals(d.Id, name, StringComparison.Ordinal)) ?? domains.Find(d => string.Equals(d.Name, name, StringComparison.OrdinalIgnoreCase)))?.Id
            ?? throw new NetBrainApiException(NetBrainApiErrorKind.NotFound, "NetBrain lists no domain named '" + name + "' in that tenant; it lists: "
                + string.Join(", ", domains.Select(d => d.Name)) + ".");
    }

    private async Task<TEnvelope> SendOnceAsync<TEnvelope>(NetBrainRequest request, string? token, JsonTypeInfo<TEnvelope> envelope, CancellationToken cancellationToken)
        where TEnvelope : NetBrainEnvelope
    {
        using HttpRequestMessage message = Message(request, token);
        using Activity? activity = Start(request);
        long started = _time.GetTimestamp();
        NetBrainLog.Sending(_logger, request.Method.Method, request.Template);
        using HttpResponseMessage response = await SendHttpAsync(message, HttpCompletionOption.ResponseContentRead, cancellationToken).ConfigureAwait(false);
        if (!response.IsSuccessStatusCode) throw await RefusalAsync(request, response, started, activity, cancellationToken).ConfigureAwait(false);
        TEnvelope? reply = await response.Content.ReadFromJsonAsync(envelope, cancellationToken).ConfigureAwait(false)
            ?? throw new InvalidDataException("NetBrain answered " + request.Method.Method + " " + request.Template + " with an empty body.");
        Answered(request, (int)response.StatusCode, reply.StatusCode, started, activity);
        if (reply.StatusCode != NetBrainEnvelope.Success) throw Refused(request, reply.StatusCode, reply.StatusDescription, (int)response.StatusCode, activity, reply.Rest);
        return reply;
    }

    private async Task<JsonElement> SendRawOnceAsync(NetBrainRequest request, string token, IReadOnlyCollection<int> accepted, CancellationToken cancellationToken)
    {
        using HttpRequestMessage message = Message(request, token);
        using Activity? activity = Start(request);
        long started = _time.GetTimestamp();
        NetBrainLog.Sending(_logger, request.Method.Method, request.Template);
        using HttpResponseMessage response = await SendHttpAsync(message, HttpCompletionOption.ResponseContentRead, cancellationToken).ConfigureAwait(false);
        if (!response.IsSuccessStatusCode) throw await RefusalAsync(request, response, started, activity, cancellationToken).ConfigureAwait(false);
        JsonElement reply = await response.Content.ReadFromJsonAsync(NetBrainJsonContext.Default.JsonElement, cancellationToken).ConfigureAwait(false);
        int status = StatusOf(reply, out string? description);
        Answered(request, (int)response.StatusCode, status, started, activity);
        // A reply without a status code (a file, a bare list) is taken as it is.
        if (status != 0 && status != NetBrainEnvelope.Success && !accepted.Contains(status)) throw Refused(request, status, description, (int)response.StatusCode, activity, NetBrainApiException.RestOf(reply));
        return reply;
    }

    private async Task<string?> DownloadOnceAsync(NetBrainRequest request, string token, Stream destination, CancellationToken cancellationToken)
    {
        using HttpRequestMessage message = Message(request, token);
        message.Headers.Accept.Clear();
        message.Headers.Accept.ParseAdd("*/*");
        using Activity? activity = Start(request);
        long started = _time.GetTimestamp();
        NetBrainLog.Sending(_logger, request.Method.Method, request.Template);
        using HttpResponseMessage response = await SendHttpAsync(message, HttpCompletionOption.ResponseHeadersRead, cancellationToken).ConfigureAwait(false);
        if (!response.IsSuccessStatusCode) throw await RefusalAsync(request, response, started, activity, cancellationToken).ConfigureAwait(false);
        if (response.Content.Headers.ContentType?.MediaType is { } type && type.EndsWith("json", StringComparison.OrdinalIgnoreCase))
        {
            // A JSON reply is NetBrain's envelope (a refusal, or an expired ticket) more often than the file itself.
            byte[] body = await response.Content.ReadAsByteArrayAsync(cancellationToken).ConfigureAwait(false);
            int status = 0;
            string? description = null;
            try
            {
                using JsonDocument document = JsonDocument.Parse(body);
                status = StatusOf(document.RootElement, out description);
            }
            catch (JsonException)
            {
                // Not JSON after all: the file is what it is.
            }
            Answered(request, (int)response.StatusCode, status, started, activity);
            if (status != 0 && status != NetBrainEnvelope.Success) throw Refused(request, status, description, (int)response.StatusCode, activity);
            await destination.WriteAsync(body, cancellationToken).ConfigureAwait(false);
            return FileName(response);
        }
        Answered(request, (int)response.StatusCode, 0, started, activity);
        await response.Content.CopyToAsync(destination, cancellationToken).ConfigureAwait(false);
        return FileName(response);
    }

    /// <summary>
    /// Sends a message through the client's pipeline. The pipeline's per-attempt timeout is Polly's
    /// <see cref="Polly.Timeout.TimeoutRejectedException"/>; callers are promised a <see cref="TimeoutException"/>.
    /// </summary>
    private async Task<HttpResponseMessage> SendHttpAsync(HttpRequestMessage message, HttpCompletionOption completion, CancellationToken cancellationToken)
    {
        try
        {
            return await _http.SendAsync(message, completion, cancellationToken).ConfigureAwait(false);
        }
        catch (Polly.Timeout.TimeoutRejectedException timeout)
        {
            throw new TimeoutException("NetBrain did not answer " + message.Method.Method + " " + message.RequestUri?.AbsolutePath + " in time.", timeout);
        }
    }

    /// <summary>The file name a download's <c>Content-Disposition</c> gives, stripped of any folder so it cannot name a place to write.</summary>
    private static string? FileName(HttpResponseMessage response)
    {
        string? name = response.Content.Headers.ContentDisposition is { } disposition ? disposition.FileNameStar ?? disposition.FileName : null;
        name = name?.Trim().Trim('"');
        if (string.IsNullOrEmpty(name)) return null;
        name = name[(name.LastIndexOfAny(['/', '\\']) + 1)..];
        return name.Length == 0 || name is "." or ".." || name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 ? null : name;
    }

    private HttpRequestMessage Message(NetBrainRequest request, string? token)
    {
        HttpRequestMessage message = new(request.Method, new Uri(_apiBase, request.BuildPath().TrimStart('/')));
        message.Headers.Accept.ParseAdd("application/json");
        if (token is not null) message.Headers.TryAddWithoutValidation(TokenHeader, token);
        message.Content = request.CreateContent();
        return message;
    }

    private static Activity? Start(NetBrainRequest request)
    {
        Activity? activity = NetBrainTelemetry.Source.StartActivity("NetBrain " + request.Method.Method + " " + request.Template, ActivityKind.Client);
        activity?.SetTag("http.request.method", request.Method.Method);
        activity?.SetTag("url.template", request.Template);
        return activity;
    }

    private void Answered(NetBrainRequest request, int httpStatus, int statusCode, long started, Activity? activity)
    {
        NetBrainLog.Answered(_logger, request.Method.Method, request.Template, httpStatus, statusCode, (long)_time.GetElapsedTime(started).TotalMilliseconds);
        activity?.SetTag("http.response.status_code", httpStatus);
        activity?.SetTag("netbrain.status_code", statusCode);
        Measure(request, httpStatus, statusCode, started, null);
    }

    /// <summary>Records a call's duration, tagged as OpenTelemetry's HTTP client conventions tag it, plus NetBrain's status code.</summary>
    private void Measure(NetBrainRequest request, int httpStatus, int statusCode, long started, string? errorType)
    {
        if (!NetBrainTelemetry.RequestDuration.Enabled) return;
        TagList tags = new()
        {
            { "http.request.method", request.Method.Method },
            { "url.template", request.Template },
            { "http.response.status_code", httpStatus },
        };
        if (statusCode != 0) tags.Add("netbrain.status_code", statusCode);
        if (errorType is not null) tags.Add("error.type", errorType);
        NetBrainTelemetry.RequestDuration.Record(_time.GetElapsedTime(started).TotalSeconds, tags);
    }

    private NetBrainApiException Refused(NetBrainRequest request, int statusCode, string? description, int httpStatus, Activity? activity, IReadOnlyDictionary<string, JsonElement>? rest = null)
    {
        NetBrainApiException refusal = NetBrainApiException.Refused(statusCode, description, httpStatus, request.Method.Method, request.Template, rest);
        NetBrainLog.Refused(_logger, request.Method.Method, request.Template, statusCode, description, refusal.Kind);
        activity?.SetStatus(ActivityStatusCode.Error, string.Create(CultureInfo.InvariantCulture, $"{statusCode}"));
        return refusal;
    }

    private async Task<NetBrainApiException> RefusalAsync(NetBrainRequest request, HttpResponseMessage response, long started, Activity? activity, CancellationToken cancellationToken)
    {
        // An HTTP error may still carry NetBrain's envelope; read it when it does, so the refusal names NetBrain's code.
        int status = 0;
        string? description = response.ReasonPhrase;
        IReadOnlyDictionary<string, JsonElement>? rest = null;
        try
        {
            JsonElement body = await response.Content.ReadFromJsonAsync(NetBrainJsonContext.Default.JsonElement, cancellationToken).ConfigureAwait(false);
            status = StatusOf(body, out string? text);
            description = text ?? description;
            rest = NetBrainApiException.RestOf(body);
        }
        catch (JsonException)
        {
            // Not JSON (an HTML error page from a proxy): the HTTP status is all there is.
        }
        Measure(request, (int)response.StatusCode, status, started, ((int)response.StatusCode).ToString(CultureInfo.InvariantCulture));
        return Refused(request, status, description, (int)response.StatusCode, activity, rest);
    }

    private static int StatusOf(JsonElement reply, out string? description)
    {
        description = null;
        if (reply.ValueKind != JsonValueKind.Object) return 0;
        int status = 0;
        foreach (JsonProperty property in reply.EnumerateObject())
        {
            if (property.NameEquals("statusCode") && property.Value.ValueKind == JsonValueKind.Number) status = property.Value.GetInt32();
            // Some pages answer the code as text ("790200"); the typed replies read it either way, so must this.
            else if (property.NameEquals("statusCode") && property.Value.ValueKind == JsonValueKind.String
                && int.TryParse(property.Value.GetString(), NumberStyles.None, CultureInfo.InvariantCulture, out int parsed)) status = parsed;
            else if (property.NameEquals("statusDescription") && property.Value.ValueKind == JsonValueKind.String) description = property.Value.GetString();
        }
        return status;
    }

    /// <summary>A token and, for OAuth, when it expires.</summary>
    private sealed record Session(string Token, DateTimeOffset? ExpiresAt);
}
