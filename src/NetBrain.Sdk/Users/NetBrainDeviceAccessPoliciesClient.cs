// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Http;
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.Users;

/// <summary>
/// Reads and changes the device access policies of the current domain and which users hold them (Device Access
/// Control); the same in every release family. A policy is named by its name in every call. Where a user call takes an
/// authentication server, <see langword="null"/> looks on every server and <c>NetBrain</c> on the local one.
/// </summary>
public class NetBrainDeviceAccessPoliciesClient
{
    private const string PoliciesPath = "/V1/CMDB/DeviceAccessPolicy";
    private const string UserPoliciesPath = "/V1/CMDB/UserDeviceAccessPolicy";

    /// <summary>NetBrain's status code for a name that names nothing (its policy pages document no codes; the user pages use this one).</summary>
    private const int DoesNotExist = 791006;

    private readonly NetBrainTransport? _transport;

    /// <summary>Initializes a client for a mock, which overrides the members it uses.</summary>
    protected NetBrainDeviceAccessPoliciesClient()
    {
    }

    internal NetBrainDeviceAccessPoliciesClient(NetBrainTransport transport) => _transport = transport;

    private protected NetBrainTransport Transport =>
        _transport ?? throw new InvalidOperationException("This client was made for a mock; override the members the test uses.");

    /// <summary>Answers every device access policy of the current domain.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The policies.</returns>
    public virtual Task<IReadOnlyList<NetBrainDeviceAccessPolicy>> GetAllAsync(CancellationToken cancellationToken = default) =>
        Transport.SendAsync(NetBrainRequest.Get(PoliciesPath), UsersJsonContext.Default.DeviceAccessPoliciesEnvelope,
            static reply => (IReadOnlyList<NetBrainDeviceAccessPolicy>)(reply.Policies ?? []), cancellationToken);

    /// <summary>Gets a handle on the policy named <paramref name="name"/>; no call is made until one of its methods is.</summary>
    /// <param name="name">The policy name.</param>
    /// <returns>The handle.</returns>
    public virtual NetBrainDeviceAccessPolicyClient this[string name]
    {
        get
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            return new NetBrainDeviceAccessPolicyClient(this, name);
        }
    }

    /// <summary>Answers the policy named <paramref name="name"/>.</summary>
    /// <param name="name">The policy name.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The policy.</returns>
    /// <exception cref="NetBrainNotFoundException">The current domain has no policy by that name.</exception>
    public virtual async Task<NetBrainDeviceAccessPolicy> GetAsync(string name, CancellationToken cancellationToken = default) =>
        await FindAsync(name, cancellationToken).ConfigureAwait(false)
        ?? throw new NetBrainNotFoundException("The current domain has no device access policy named '" + name + "'.");

    /// <summary>Answers the policy named <paramref name="name"/>, or <see langword="null"/> when the current domain has none by that name.</summary>
    /// <param name="name">The policy name.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The policy, or <see langword="null"/>.</returns>
    /// <remarks>
    /// NetBrain's page lists <c>name</c> under path parameters, but its examples send it as a query parameter, which
    /// this follows.
    /// </remarks>
    public virtual async Task<NetBrainDeviceAccessPolicy?> FindAsync(string name, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        try
        {
            return await Transport.SendAsync(NetBrainRequest.Get(PoliciesPath).Query("name", name), UsersJsonContext.Default.DeviceAccessPoliciesEnvelope,
                reply => (reply.Policies ?? []).Find(p => string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase)), cancellationToken).ConfigureAwait(false);
        }
        catch (NetBrainApiException refusal) when (refusal.StatusCode == DoesNotExist)
        {
            return null;
        }
    }

    /// <summary>Creates a device access policy (<c>POST /V1/CMDB/DeviceAccessPolicy</c>).</summary>
    /// <param name="policy">The policy.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    public virtual Task CreateAsync(NetBrainDeviceAccessPolicyDefinition policy, CancellationToken cancellationToken = default)
    {
        Validate(policy);
        NetBrainRequest request = NetBrainRequest.Post(PoliciesPath)
            .Body(DeviceAccessPolicyRequest.From(policy, null), UsersJsonContext.Default.DeviceAccessPolicyRequest);
        return Transport.SendAsync(request, cancellationToken);
    }

    /// <summary>
    /// Changes a device access policy, named by <see cref="NetBrainDeviceAccessPolicyDefinition.Name"/>, to
    /// <paramref name="policy"/>: NetBrain requires its privileges and scope again. The user needs the domain management
    /// privilege.
    /// </summary>
    /// <param name="policy">The policy as it should be.</param>
    /// <param name="newName">A new name, or <see langword="null"/> to keep it.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    public virtual Task UpdateAsync(NetBrainDeviceAccessPolicyDefinition policy, string? newName = null, CancellationToken cancellationToken = default)
    {
        Validate(policy);
        NetBrainRequest request = NetBrainRequest.Put(PoliciesPath)
            .Body(DeviceAccessPolicyRequest.From(policy, newName), UsersJsonContext.Default.DeviceAccessPolicyRequest);
        return Transport.SendAsync(request, cancellationToken);
    }

    /// <summary>Deletes a device access policy.</summary>
    /// <param name="name">The policy name.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    /// <remarks>
    /// NetBrain's page heads the call <c>DELETE /V1/CMDB/DeviceAccessPolicy/{policyName}</c> but its URL line leaves the
    /// name out; its examples put it in the path, which this follows (docs/upstream-defects.md, HEADING-URL-1e70a3).
    /// </remarks>
    public virtual Task DeleteAsync(string name, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return Transport.SendAsync(NetBrainRequest.Delete(PoliciesPath + "/{policyName}").Route("policyName", name), cancellationToken);
    }

    /// <summary>Answers the names of the device access policies a user holds.</summary>
    /// <param name="userName">The user name.</param>
    /// <param name="authenticationServer">The account's authentication server; every server when <see langword="null"/>.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The policy names.</returns>
    public virtual Task<IReadOnlyList<string>> GetUserPoliciesAsync(string userName, string? authenticationServer = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userName);
        NetBrainRequest request = NetBrainRequest.Get(UserPoliciesPath).Query("authenticationServer", authenticationServer).Query("userName", userName);
        return Transport.SendAsync(request, UsersJsonContext.Default.PolicyNamesEnvelope,
            static reply => (IReadOnlyList<string>)(reply.Policies ?? []), cancellationToken);
    }

    /// <summary>Answers the users of the current domain who hold a device access policy.</summary>
    /// <param name="name">The policy name.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The users, by name and authentication server.</returns>
    public virtual Task<IReadOnlyList<NetBrainUserReference>> GetPolicyUsersAsync(string name, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return Transport.SendAsync(NetBrainRequest.Get(UserPoliciesPath + "/UsersOfDeviceAccessPolicy").Query("name", name),
            UsersJsonContext.Default.PolicyUsersEnvelope, static reply => (IReadOnlyList<NetBrainUserReference>)(reply.Users ?? []), cancellationToken);
    }

    /// <summary>Gives a user exactly these device access policies, in place of those the user holds; none removes them all.</summary>
    /// <param name="userName">The user name.</param>
    /// <param name="policies">The policy names; empty to remove every policy from the user.</param>
    /// <param name="authenticationServer">The account's authentication server; every server when <see langword="null"/>.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    public virtual Task ReplaceUserPoliciesAsync(string userName, IReadOnlyList<string> policies, string? authenticationServer = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userName);
        ArgumentNullException.ThrowIfNull(policies);
        NetBrainRequest request = NetBrainRequest.Post(UserPoliciesPath)
            .Body(new UserPoliciesRequest(authenticationServer, userName, policies), UsersJsonContext.Default.UserPoliciesRequest);
        return Transport.SendAsync(request, cancellationToken);
    }

    /// <summary>Adds device access policies to those a user holds. The user making the call needs the share policy management privilege.</summary>
    /// <param name="userName">The user name.</param>
    /// <param name="policies">The policy names.</param>
    /// <param name="authenticationServer">The account's authentication server; every server when <see langword="null"/>.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    public virtual Task AddUserPoliciesAsync(string userName, IReadOnlyList<string> policies, string? authenticationServer = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userName);
        RequireSome(policies);
        NetBrainRequest request = NetBrainRequest.Post(UserPoliciesPath + "/AssignDeviceAccessPolicies")
            .Body(new UserPoliciesRequest(authenticationServer, userName, policies), UsersJsonContext.Default.UserPoliciesRequest);
        return Transport.SendAsync(request, cancellationToken);
    }

    /// <summary>Removes device access policies from a user (<c>DELETE /V1/CMDB/UserDeviceAccessPolicy</c>, with a body).</summary>
    /// <param name="userName">The user name; NetBrain's page takes no authentication server for this call.</param>
    /// <param name="policies">The policy names; at least one.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    public virtual Task RemoveUserPoliciesAsync(string userName, IReadOnlyList<string> policies, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userName);
        RequireSome(policies);
        NetBrainRequest request = NetBrainRequest.Delete(UserPoliciesPath)
            .Body(new UserPoliciesRequest(null, userName, policies), UsersJsonContext.Default.UserPoliciesRequest);
        return Transport.SendAsync(request, cancellationToken);
    }

    private static void Validate(NetBrainDeviceAccessPolicyDefinition policy)
    {
        ArgumentNullException.ThrowIfNull(policy);
        ArgumentException.ThrowIfNullOrWhiteSpace(policy.Name, nameof(policy));
        if (policy.Privileges is not { Count: > 0 }) throw new ArgumentException("Give the policy at least one privilege.", nameof(policy));
        if (policy.SiteIds is { Count: > 0 } && policy.SitePaths is { Count: > 0 })
            throw new ArgumentException("Name the policy's sites by id or by path, not both: NetBrain would ignore the paths.", nameof(policy));
        if (policy.SitePaths is { } paths && paths.Any(p => p.IsEmpty))
            throw new ArgumentException("The empty path names no site.", nameof(policy));
    }

    private static void RequireSome(IReadOnlyList<string> policies)
    {
        ArgumentNullException.ThrowIfNull(policies);
        if (policies.Count == 0) throw new ArgumentException("Name at least one policy.", nameof(policies));
    }
}
