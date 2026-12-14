// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Users;

/// <summary>
/// One user account, named by its user name: what <see cref="NetBrainUsersClient"/>'s indexer answers, without a call
/// (ADR 0009 §6). Each method is the users client's method for this name; where accounts of several authentication
/// servers share the name, pass the server to the method.
/// </summary>
/// <example>
/// <code>
/// NetBrainUserClient jdoe = netbrain.Users["jdoe"];
/// NetBrainUser? account = await jdoe.FindAsync();
/// IReadOnlyList&lt;NetBrainUserSession&gt; sessions = await jdoe.GetUsageDetailsAsync(since: DateTimeOffset.UtcNow.AddDays(-7));
/// </code>
/// </example>
public class NetBrainUserClient
{
    private readonly NetBrainUsersClient? _users;

    /// <summary>Initializes a handle for a mock, which overrides the members it uses.</summary>
    protected NetBrainUserClient()
    {
        UserName = string.Empty;
    }

    internal NetBrainUserClient(NetBrainUsersClient users, string userName)
    {
        _users = users;
        UserName = userName;
    }

    /// <summary>Gets the user name.</summary>
    public virtual string UserName { get; }

    private NetBrainUsersClient Users =>
        _users ?? throw new InvalidOperationException("This handle was made for a mock; override the members the test uses.");

    /// <summary>Answers the account.</summary>
    /// <param name="authenticationServer">The account's authentication server (<c>NetBrain</c> for a local one), when two servers have the name.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The account.</returns>
    /// <exception cref="NetBrainNotFoundException">NetBrain has no account by this name.</exception>
    public virtual Task<NetBrainUser> GetAsync(string? authenticationServer = null, CancellationToken cancellationToken = default) =>
        Users.GetAsync(UserName, authenticationServer, cancellationToken);

    /// <summary>Answers the account, or <see langword="null"/> when NetBrain has none by this name.</summary>
    /// <param name="authenticationServer">The account's authentication server (<c>NetBrain</c> for a local one), when two servers have the name.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The account, or <see langword="null"/>.</returns>
    public virtual Task<NetBrainUser?> FindAsync(string? authenticationServer = null, CancellationToken cancellationToken = default) =>
        Users.FindAsync(UserName, authenticationServer, cancellationToken);

    /// <summary>Deletes the account.</summary>
    /// <param name="authenticationServer">
    /// The account's authentication server (<c>NetBrain</c> for a local one); looked up first when left out, as
    /// <see cref="NetBrainUsersClient.DeleteAsync"/> does.
    /// </param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes when NetBrain has deleted it.</returns>
    public virtual Task DeleteAsync(string? authenticationServer = null, CancellationToken cancellationToken = default) =>
        Users.DeleteAsync(UserName, authenticationServer, cancellationToken);

    /// <summary>Answers the account's sessions: each sign-in with its tenant, domain, machine and duration.</summary>
    /// <param name="authenticationServer">The account's authentication server, when two servers have the name.</param>
    /// <param name="tenantId">Only this tenant; all when <see langword="null"/>.</param>
    /// <param name="domainId">Only this domain; all of the tenant's when <see langword="null"/>.</param>
    /// <param name="since">The start of the period; NetBrain's installation when <see langword="null"/>.</param>
    /// <param name="until">The end of the period; now when <see langword="null"/>.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>One line per session.</returns>
    public virtual Task<IReadOnlyList<NetBrainUserSession>> GetUsageDetailsAsync(string? authenticationServer = null, string? tenantId = null, string? domainId = null, DateTimeOffset? since = null, DateTimeOffset? until = null, CancellationToken cancellationToken = default) =>
        Users.GetUsageDetailsAsync(UserName, authenticationServer, tenantId, domainId, since, until, cancellationToken);

    /// <summary>Answers the user name.</summary>
    /// <returns>The user name.</returns>
    public override string ToString() => UserName;
}
