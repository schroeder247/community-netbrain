// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Text.Json.Serialization.Metadata;
using Community.NetBrain.Http;
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.Users;

/// <summary>
/// Reads, saves and deletes external authentication configurations, the AD and LDAP servers NetBrain signs users in
/// against, and searches their user groups (External Authentication; R12.3 and later). A configuration is named by its
/// alias.
/// </summary>
/// <remarks>
/// NetBrain documents every one of these calls under <c>/V1/CMDB/ExternalAuthtication</c>, a misspelling of
/// "Authentication" that its headings, URL lines and examples all share, so it is most likely the path the server
/// serves; this client sends that path. Should the server answer HTTP 404, the call is sent once more under the
/// corrected spelling, and when that is not served either, the first refusal is thrown (docs/upstream-defects.md,
/// NB-API-004).
/// </remarks>
public class NetBrainExternalAuthenticationClient
{
    /// <summary>The path segment as NetBrain documents and most likely serves it; the one place it is spelled.</summary>
    internal const string DocumentedSegment = "ExternalAuthtication";

    /// <summary>The path segment spelled correctly, tried when the documented one is not served.</summary>
    internal const string CorrectedSegment = "ExternalAuthentication";

    private readonly NetBrainTransport? _transport;

    /// <summary>Initializes a client for a mock, which overrides the members it uses.</summary>
    protected NetBrainExternalAuthenticationClient()
    {
    }

    internal NetBrainExternalAuthenticationClient(NetBrainTransport transport) => _transport = transport;

    private protected NetBrainTransport Transport =>
        _transport ?? throw new InvalidOperationException("This client was made for a mock; override the members the test uses.");

    /// <summary>Gets a handle on the configuration named <paramref name="name"/>; no call is made until one of its methods is.</summary>
    /// <param name="name">The configuration's alias.</param>
    /// <returns>The handle.</returns>
    public virtual NetBrainExternalAuthenticationConfigurationClient this[string name]
    {
        get
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            return new NetBrainExternalAuthenticationConfigurationClient(this, name);
        }
    }

    /// <summary>Answers the configuration named <paramref name="name"/>.</summary>
    /// <param name="name">The configuration's alias.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The configuration.</returns>
    /// <exception cref="NetBrainNotFoundException">NetBrain sends no configuration by that name.</exception>
    public virtual async Task<NetBrainExternalAuthentication> GetAsync(string name, CancellationToken cancellationToken = default) =>
        await FindAsync(name, cancellationToken).ConfigureAwait(false)
        ?? throw new NetBrainNotFoundException("NetBrain has no external authentication named '" + name + "'.");

    /// <summary>
    /// Answers the configuration named <paramref name="name"/>, or <see langword="null"/> when NetBrain sends none or
    /// refuses with a not-found code (its page documents none).
    /// </summary>
    /// <param name="name">The configuration's alias.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The configuration, or <see langword="null"/>.</returns>
    public virtual async Task<NetBrainExternalAuthentication?> FindAsync(string name, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        try
        {
            return await SendAsync(segment => NetBrainRequest.Get("/V1/CMDB/" + segment).Query("alias", name),
                UsersJsonContext.Default.ExternalAuthenticationEnvelope, static reply => reply.ExternalAuth, cancellationToken).ConfigureAwait(false);
        }
        catch (NetBrainApiException refusal) when (refusal.Kind == NetBrainApiErrorKind.NotFound && refusal.StatusCode != 0)
        {
            return null;
        }
    }

    /// <summary>
    /// Saves a configuration: the one with its <see cref="NetBrainExternalAuthentication.Id"/> when it has one, a new one
    /// when it has none (<c>POST /V1/CMDB/ExternalAuthtication/SaveExternalAuth</c>).
    /// </summary>
    /// <param name="configuration">The configuration, such as one read with <see cref="GetAsync"/> and changed with <c>with</c>.</param>
    /// <param name="testUserName">An account of the server for NetBrain to test the configuration with, as its example does.</param>
    /// <param name="testPassword">That account's password; a secret, sent and never logged.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    /// <remarks>
    /// NetBrain documents one save call. Its example sends an id and its table lists none, so a new configuration is
    /// sent without one. The table also lists the three role flags beside the server, where the example, which this
    /// follows, puts them on each group (<see cref="NetBrainExternalGroup"/>).
    /// </remarks>
    public virtual Task SetAsync(NetBrainExternalAuthentication configuration, string? testUserName = null, string? testPassword = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        ArgumentException.ThrowIfNullOrWhiteSpace(configuration.Alias, nameof(configuration));
        ArgumentNullException.ThrowIfNull(configuration.Server, nameof(configuration));
        ArgumentException.ThrowIfNullOrWhiteSpace(configuration.Server.Address, nameof(configuration));
        SaveExternalAuthRequest body = new(configuration.Server, string.IsNullOrEmpty(configuration.Id) ? null : configuration.Id, configuration.Alias,
            configuration.Description, configuration.Type, configuration.Enabled, testUserName, testPassword);
        return SendAsync(segment => NetBrainRequest.Post("/V1/CMDB/" + segment + "/SaveExternalAuth").Body(body, UsersJsonContext.Default.SaveExternalAuthRequest),
            NetBrainJsonContext.Default.NetBrainEnvelope, static _ => true, cancellationToken);
    }

    /// <summary>Deletes the configuration named <paramref name="name"/>.</summary>
    /// <param name="name">The configuration's alias.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    public virtual Task DeleteAsync(string name, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return SendAsync(segment => NetBrainRequest.Delete("/V1/CMDB/" + segment).Query("alias", name),
            NetBrainJsonContext.Default.NetBrainEnvelope, static _ => true, cancellationToken);
    }

    /// <summary>
    /// Lists the user groups of an external server, a page at a time as the caller reads (stop reading and no further page
    /// is asked for). The server need not be saved: this is how groups are found before a configuration is.
    /// </summary>
    /// <param name="type">The kind of server.</param>
    /// <param name="server">The server's connection, with <see cref="NetBrainExternalServer.ConnectName"/> and <see cref="NetBrainExternalServer.ConnectPassword"/>; its groups and mappings are not sent.</param>
    /// <param name="keyword">Only groups matching this; all when <see langword="null"/>.</param>
    /// <param name="cancellationToken">Cancels the listing.</param>
    /// <returns>The groups.</returns>
    /// <remarks>NetBrain's table names a group's distinguished name <c>paths</c>; its example, which this follows, <c>path</c>.</remarks>
    public virtual IAsyncEnumerable<NetBrainExternalGroupMatch> EnumerateGroupsAsync(NetBrainAuthenticationType type, NetBrainExternalServer server, string? keyword = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(server);
        ArgumentException.ThrowIfNullOrWhiteSpace(server.Address, nameof(server));
        return SearchPagesAsync(type, SearchServerWire.From(server), keyword ?? string.Empty, cancellationToken);
    }

    private async IAsyncEnumerable<NetBrainExternalGroupMatch> SearchPagesAsync(NetBrainAuthenticationType type, SearchServerWire server, string keyword, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        string? previousFirst = null;
        for (int page = 1; ; page++)
        {
            SearchGroupRequest body = new(type, page, keyword, server);
            GroupSearchPage? found = await SendAsync(segment => NetBrainRequest.Post("/V1/CMDB/" + segment + "/SearchGroup").Body(body, UsersJsonContext.Default.SearchGroupRequest),
                UsersJsonContext.Default.GroupSearchEnvelope, static reply => reply.Group, cancellationToken).ConfigureAwait(false);
            List<NetBrainExternalGroupMatch> groups = found?.Content ?? [];
            // A server that ignores pageIndex answers the first page again.
            if (groups.Count == 0 || string.Equals(groups[0].Path ?? groups[0].Name, previousFirst, StringComparison.Ordinal)) yield break;
            foreach (NetBrainExternalGroupMatch group in groups) yield return group;
            if (found?.NeedMore != true) yield break;
            previousFirst = groups[0].Path ?? groups[0].Name;
        }
    }

    /// <summary>Sends a call under the documented segment and, on HTTP 404, once more under the corrected one.</summary>
    private async Task<TResult> SendAsync<TEnvelope, TResult>(Func<string, NetBrainRequest> request, JsonTypeInfo<TEnvelope> envelope, Func<TEnvelope, TResult> select, CancellationToken cancellationToken)
        where TEnvelope : NetBrainEnvelope
    {
        NetBrainApiException notServed;
        try
        {
            return await Transport.SendAsync(request(DocumentedSegment), envelope, select, cancellationToken).ConfigureAwait(false);
        }
        catch (NetBrainApiException refusal) when (refusal.HttpStatus == 404)
        {
            notServed = refusal;
        }
        NetBrainRequest corrected = request(CorrectedSegment);
        NetBrainLog.ExternalAuthenticationRespelled(Transport.Logger, corrected.Method.Method, notServed.Path ?? DocumentedSegment, corrected.Template);
        try
        {
            return await Transport.SendAsync(corrected, envelope, select, cancellationToken).ConfigureAwait(false);
        }
        catch (NetBrainApiException refusal) when (refusal.HttpStatus == 404)
        {
            // Neither spelling is served: the documented path's refusal is the one to report.
            ExceptionDispatchInfo.Throw(notServed);
            throw;
        }
    }
}
