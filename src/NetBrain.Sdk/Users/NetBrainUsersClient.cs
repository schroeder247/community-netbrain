// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Http;
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.Users;

/// <summary>
/// Reads and changes user accounts and their usage (User Management); the same in every release family.
/// <see cref="NetBrainR11UsersClient"/> adds the AD and LDAP sync of R11.1a. Where a name is shared by accounts of
/// several authentication servers, NetBrain refuses the call (792032) until the server is named.
/// </summary>
public class NetBrainUsersClient
{
    private const string UsersPath = "/V1/CMDB/Users";

    /// <summary>NetBrain's status code for a user name that names no account.</summary>
    private const int DoesNotExist = 791006;

    /// <summary>The authentication server NetBrain names local accounts by.</summary>
    private const string LocalServer = "NetBrain";

    private readonly NetBrainTransport? _transport;

    /// <summary>Initializes a client for a mock, which overrides the members it uses.</summary>
    protected NetBrainUsersClient()
    {
    }

    internal NetBrainUsersClient(NetBrainTransport transport) => _transport = transport;

    private protected NetBrainTransport Transport =>
        _transport ?? throw new InvalidOperationException("This client was made for a mock; override the members the test uses.");

    /// <summary>Answers every user account.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The accounts.</returns>
    public virtual Task<IReadOnlyList<NetBrainUser>> GetAllAsync(CancellationToken cancellationToken = default) =>
        Transport.SendAsync(NetBrainRequest.Get(UsersPath), UsersJsonContext.Default.UsersEnvelope,
            static reply => (IReadOnlyList<NetBrainUser>)(reply.UserData ?? []), cancellationToken);

    /// <summary>Gets a handle on the account named <paramref name="userName"/>; no call is made until one of its methods is.</summary>
    /// <param name="userName">The user name.</param>
    /// <returns>The handle.</returns>
    public virtual NetBrainUserClient this[string userName]
    {
        get
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(userName);
            return new NetBrainUserClient(this, userName);
        }
    }

    /// <summary>Answers the account named <paramref name="userName"/>.</summary>
    /// <param name="userName">The user name.</param>
    /// <param name="authenticationServer">The account's authentication server (<c>NetBrain</c> for a local one), when two servers have the name.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The account.</returns>
    /// <exception cref="NetBrainNotFoundException">NetBrain has no account by that name.</exception>
    public virtual async Task<NetBrainUser> GetAsync(string userName, string? authenticationServer = null, CancellationToken cancellationToken = default) =>
        await FindAsync(userName, authenticationServer, cancellationToken).ConfigureAwait(false)
        ?? throw new NetBrainNotFoundException("NetBrain has no user named '" + userName + "'.");

    /// <summary>Answers the account named <paramref name="userName"/>, or <see langword="null"/> when NetBrain has none by that name.</summary>
    /// <param name="userName">The user name.</param>
    /// <param name="authenticationServer">The account's authentication server (<c>NetBrain</c> for a local one), when two servers have the name.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The account, or <see langword="null"/>.</returns>
    public virtual async Task<NetBrainUser?> FindAsync(string userName, string? authenticationServer = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userName);
        NetBrainRequest request = NetBrainRequest.Get(UsersPath).Query("username", userName).Query("authenticationServer", authenticationServer);
        try
        {
            return await Transport.SendAsync(request, UsersJsonContext.Default.UsersEnvelope,
                reply => (reply.UserData ?? []).Find(u => string.Equals(u.UserName, userName, StringComparison.OrdinalIgnoreCase)), cancellationToken).ConfigureAwait(false);
        }
        catch (NetBrainApiException refusal) when (refusal.StatusCode == DoesNotExist)
        {
            return null;
        }
    }

    /// <summary>Creates a user account (<c>POST /V1/CMDB/Users</c>).</summary>
    /// <param name="user">The account; <see cref="NetBrainUserDefinition.AllowChangePassword"/> and <see cref="NetBrainUserDefinition.IsSystemAdmin"/>, which NetBrain requires, are sent as <see langword="false"/> when unset.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    public virtual Task CreateAsync(NetBrainUserDefinition user, CancellationToken cancellationToken = default)
    {
        Validate(user);
        NetBrainRequest request = NetBrainRequest.Post(UsersPath).Body(UserRequest.From(user, create: true), UsersJsonContext.Default.UserRequest);
        return Transport.SendAsync(request, cancellationToken);
    }

    /// <summary>Changes a user account, named by <see cref="NetBrainUserDefinition.UserName"/> (<c>PUT /V1/CMDB/Users</c>).</summary>
    /// <param name="user">The account; what is <see langword="null"/> is left as it is.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    /// <remarks>
    /// NetBrain's page marks the password required, but its example changes an account without one, and its own note
    /// says an empty field changes nothing; the password is sent only when given.
    /// </remarks>
    public virtual Task UpdateAsync(NetBrainUserDefinition user, CancellationToken cancellationToken = default)
    {
        Validate(user);
        NetBrainRequest request = NetBrainRequest.Put(UsersPath).Body(UserRequest.From(user, create: false), UsersJsonContext.Default.UserRequest);
        return Transport.SendAsync(request, cancellationToken);
    }

    /// <summary>Deletes a user account.</summary>
    /// <param name="userName">The user name.</param>
    /// <param name="authenticationServer">
    /// The account's authentication server (<c>NetBrain</c> for a local one). When left out, the account is looked up
    /// first: a local account is deleted as such, and NetBrain refuses a name that accounts of several servers share.
    /// </param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    /// <exception cref="NetBrainNotFoundException">No server was named and NetBrain has no account by that name.</exception>
    /// <remarks>
    /// From 7.1a3 on, NetBrain's page heads the call <c>DELETE /V1/CMDB/Users/{userName}/{authenticationserver}</c> but
    /// its URL line says <c>/V1/CMDB/Users</c>; its examples name both in the path, which this follows
    /// (docs/upstream-defects.md, HEADING-URL-ea22da). The name alone is the path only in 7.1a1 and 8.0 (docs/api-versions.md,
    /// "Endpoints that moved"): it is sent for an external account whose server was not named, whose server's name Get
    /// Users does not answer, and once more, logged as event 1301, when a server answers the two-segment path with HTTP 404.
    /// </remarks>
    public virtual async Task DeleteAsync(string userName, string? authenticationServer = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userName);
        if (string.IsNullOrWhiteSpace(authenticationServer))
        {
            NetBrainUser user = await GetAsync(userName, cancellationToken: cancellationToken).ConfigureAwait(false);
            authenticationServer = user.AuthenticationType is null or NetBrainAuthenticationType.Local ? LocalServer : null;
        }
        NetBrainRequest alone = NetBrainRequest.Delete(UsersPath + "/{userName}").Route("userName", userName);
        if (authenticationServer is null)
        {
            await Transport.SendAsync(alone, cancellationToken).ConfigureAwait(false);
            return;
        }
        NetBrainRequest both = NetBrainRequest.Delete(UsersPath + "/{userName}/{authenticationserver}").Route("userName", userName).Route("authenticationserver", authenticationServer);
        try
        {
            await Transport.SendAsync(both, cancellationToken).ConfigureAwait(false);
        }
        catch (NetBrainApiException refusal) when (refusal.HttpStatus == 404)
        {
            NetBrainLog.UserDeleteByNameAlone(Transport.Logger, both.Template, alone.Template);
            await Transport.SendAsync(alone, cancellationToken).ConfigureAwait(false);
        }
    }

    /// <summary>Answers every user's usage summary: sign-ins, first and last session, time online.</summary>
    /// <param name="tenantId">Only this tenant; all when <see langword="null"/>.</param>
    /// <param name="domainId">Only this domain; all of the tenant's when <see langword="null"/>.</param>
    /// <param name="since">The start of the period; NetBrain's installation when <see langword="null"/>.</param>
    /// <param name="until">The end of the period; now when <see langword="null"/>.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>One line per user.</returns>
    public virtual Task<IReadOnlyList<NetBrainUserUsage>> GetUsageReportAsync(string? tenantId = null, string? domainId = null, DateTimeOffset? since = null, DateTimeOffset? until = null, CancellationToken cancellationToken = default)
    {
        NetBrainRequest request = Period(NetBrainRequest.Get(UsersPath + "/UsageReport"), tenantId, domainId, since, until);
        return Transport.SendAsync(request, UsersJsonContext.Default.UsageReportEnvelope,
            static reply => (IReadOnlyList<NetBrainUserUsage>)(reply.UsageReport ?? []), cancellationToken);
    }

    /// <summary>Answers one user's sessions: each sign-in with its tenant, domain, machine and duration.</summary>
    /// <param name="userName">The user name.</param>
    /// <param name="authenticationServer">The account's authentication server, when two servers have the name.</param>
    /// <param name="tenantId">Only this tenant; all when <see langword="null"/>.</param>
    /// <param name="domainId">Only this domain; all of the tenant's when <see langword="null"/>.</param>
    /// <param name="since">The start of the period; NetBrain's installation when <see langword="null"/>.</param>
    /// <param name="until">The end of the period; now when <see langword="null"/>.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>One line per session.</returns>
    /// <remarks>
    /// NetBrain's page heads this call with the summary's path, <c>/V1/CMDB/Users/UsageReport</c>; its URL line and
    /// examples use <c>/V1/CMDB/Users/DetailUsageReport</c>, which this follows (docs/upstream-defects.md, NB-API-019).
    /// </remarks>
    public virtual Task<IReadOnlyList<NetBrainUserSession>> GetUsageDetailsAsync(string userName, string? authenticationServer = null, string? tenantId = null, string? domainId = null, DateTimeOffset? since = null, DateTimeOffset? until = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userName);
        NetBrainRequest request = Period(NetBrainRequest.Get(UsersPath + "/DetailUsageReport").Query("username", userName), tenantId, domainId, since, until)
            .Query("authenticationServer", authenticationServer);
        return Transport.SendAsync(request, UsersJsonContext.Default.UsageDetailsEnvelope,
            static reply => (IReadOnlyList<NetBrainUserSession>)(reply.UsageDetails ?? []), cancellationToken);
    }

    private static void Validate(NetBrainUserDefinition user)
    {
        ArgumentNullException.ThrowIfNull(user);
        ArgumentException.ThrowIfNullOrWhiteSpace(user.UserName, nameof(user));
        ArgumentException.ThrowIfNullOrWhiteSpace(user.Email, nameof(user));
        ArgumentException.ThrowIfNullOrWhiteSpace(user.FirstName, nameof(user));
        ArgumentException.ThrowIfNullOrWhiteSpace(user.LastName, nameof(user));
    }

    private static NetBrainRequest Period(NetBrainRequest request, string? tenantId, string? domainId, DateTimeOffset? since, DateTimeOffset? until) =>
        request.Query("tenantId", tenantId).Query("domainId", domainId).Query("fromDate", UserTime.Text(since)).Query("toDate", UserTime.Text(until));
}
