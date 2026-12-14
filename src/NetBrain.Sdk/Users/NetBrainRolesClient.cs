// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Http;
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.Users;

/// <summary>Reads and changes roles and the privileges they grant (User Roles Management); the same in every release family.</summary>
public class NetBrainRolesClient
{
    private const string RolesPath = "/V1/CMDB/Roles";

    /// <summary>NetBrain's status code for a role name that names no role.</summary>
    private const int DoesNotExist = 791006;

    private readonly NetBrainTransport? _transport;

    /// <summary>Initializes a client for a mock, which overrides the members it uses.</summary>
    protected NetBrainRolesClient()
    {
    }

    internal NetBrainRolesClient(NetBrainTransport transport) => _transport = transport;

    private protected NetBrainTransport Transport =>
        _transport ?? throw new InvalidOperationException("This client was made for a mock; override the members the test uses.");

    /// <summary>Answers every role, NetBrain's own and those created since.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The roles.</returns>
    public virtual Task<IReadOnlyList<NetBrainRole>> GetAllAsync(CancellationToken cancellationToken = default) =>
        Transport.SendAsync(NetBrainRequest.Get(RolesPath), UsersJsonContext.Default.RolesEnvelope,
            static reply => (IReadOnlyList<NetBrainRole>)(reply.RoleData ?? []), cancellationToken);

    /// <summary>Gets a handle on the role named <paramref name="roleName"/>; no call is made until one of its methods is.</summary>
    /// <param name="roleName">The role's name.</param>
    /// <returns>The handle.</returns>
    public virtual NetBrainRoleClient this[string roleName]
    {
        get
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(roleName);
            return new NetBrainRoleClient(this, roleName);
        }
    }

    /// <summary>Answers the role named <paramref name="roleName"/>.</summary>
    /// <param name="roleName">The role's name.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The role.</returns>
    /// <exception cref="NetBrainNotFoundException">NetBrain has no role by that name.</exception>
    public virtual async Task<NetBrainRole> GetAsync(string roleName, CancellationToken cancellationToken = default) =>
        await FindAsync(roleName, cancellationToken).ConfigureAwait(false)
        ?? throw new NetBrainNotFoundException("NetBrain has no role named '" + roleName + "'.");

    /// <summary>Answers the role named <paramref name="roleName"/>, or <see langword="null"/> when NetBrain has none by that name.</summary>
    /// <param name="roleName">The role's name.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The role, or <see langword="null"/>.</returns>
    public virtual async Task<NetBrainRole?> FindAsync(string roleName, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(roleName);
        try
        {
            return await Transport.SendAsync(NetBrainRequest.Get(RolesPath).Query("roleName", roleName), UsersJsonContext.Default.RolesEnvelope,
                reply => (reply.RoleData ?? []).Find(r => string.Equals(r.Name, roleName, StringComparison.OrdinalIgnoreCase)), cancellationToken).ConfigureAwait(false);
        }
        catch (NetBrainApiException refusal) when (refusal.StatusCode == DoesNotExist)
        {
            return null;
        }
    }

    /// <summary>Creates a role (<c>POST /V1/CMDB/Roles</c>).</summary>
    /// <param name="roleName">The role's name: up to 128 characters, none of <c>/ : * ? " &lt; &gt; | $</c> or a backslash.</param>
    /// <param name="description">The description.</param>
    /// <param name="privileges">The privileges the role grants.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    public virtual Task CreateAsync(string roleName, string? description = null, IReadOnlyList<NetBrainPrivilege>? privileges = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(roleName);
        NetBrainRequest request = NetBrainRequest.Post(RolesPath)
            .Body(new RoleRequest(roleName, null, description, privileges), UsersJsonContext.Default.RoleRequest);
        return Transport.SendAsync(request, cancellationToken);
    }

    /// <summary>Changes a role; what is <see langword="null"/> is left as it is.</summary>
    /// <param name="roleName">The role's name.</param>
    /// <param name="newRoleName">A new name.</param>
    /// <param name="description">A new description.</param>
    /// <param name="privileges">The privileges the role grants from now on, in place of its current ones.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    /// <remarks>
    /// Up to R12.3, NetBrain's page heads this call <c>PUT /V1/CMDB/Path/Calculation</c>, copied from another page; its
    /// URL line and examples use <c>PUT /V1/CMDB/Roles</c>, which this follows (docs/upstream-defects.md, NB-API-020).
    /// </remarks>
    public virtual Task UpdateAsync(string roleName, string? newRoleName = null, string? description = null, IReadOnlyList<NetBrainPrivilege>? privileges = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(roleName);
        NetBrainRequest request = NetBrainRequest.Put(RolesPath)
            .Body(new RoleRequest(roleName, newRoleName, description, privileges), UsersJsonContext.Default.RoleRequest);
        return Transport.SendAsync(request, cancellationToken);
    }

    /// <summary>Deletes a role.</summary>
    /// <param name="roleName">The role's name.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    public virtual Task DeleteAsync(string roleName, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(roleName);
        return Transport.SendAsync(NetBrainRequest.Delete(RolesPath + "/{roleName}").Route("roleName", roleName), cancellationToken);
    }
}
