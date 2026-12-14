// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Users;

/// <summary>
/// One role, named by its name: what <see cref="NetBrainRolesClient"/>'s indexer answers, without a call (ADR 0009 §6).
/// Each method is the roles client's method for this name.
/// </summary>
/// <example>
/// <code>
/// NetBrainRoleClient operators = netbrain.Roles["Operators"];
/// await operators.UpdateAsync(description: "Night shift");
/// NetBrainRole role = await operators.GetAsync();
/// </code>
/// </example>
public class NetBrainRoleClient
{
    private readonly NetBrainRolesClient? _roles;

    /// <summary>Initializes a handle for a mock, which overrides the members it uses.</summary>
    protected NetBrainRoleClient()
    {
        RoleName = string.Empty;
    }

    internal NetBrainRoleClient(NetBrainRolesClient roles, string roleName)
    {
        _roles = roles;
        RoleName = roleName;
    }

    /// <summary>Gets the role's name.</summary>
    public virtual string RoleName { get; }

    private NetBrainRolesClient Roles =>
        _roles ?? throw new InvalidOperationException("This handle was made for a mock; override the members the test uses.");

    /// <summary>Answers the role.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The role.</returns>
    /// <exception cref="NetBrainNotFoundException">NetBrain has no role by this name.</exception>
    public virtual Task<NetBrainRole> GetAsync(CancellationToken cancellationToken = default) => Roles.GetAsync(RoleName, cancellationToken);

    /// <summary>Answers the role, or <see langword="null"/> when NetBrain has none by this name.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The role, or <see langword="null"/>.</returns>
    public virtual Task<NetBrainRole?> FindAsync(CancellationToken cancellationToken = default) => Roles.FindAsync(RoleName, cancellationToken);

    /// <summary>Changes the role; what is <see langword="null"/> is left as it is.</summary>
    /// <param name="newRoleName">A new name.</param>
    /// <param name="description">A new description.</param>
    /// <param name="privileges">The privileges the role grants from now on, in place of its current ones.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes when NetBrain has changed it.</returns>
    public virtual Task UpdateAsync(string? newRoleName = null, string? description = null, IReadOnlyList<NetBrainPrivilege>? privileges = null, CancellationToken cancellationToken = default) =>
        Roles.UpdateAsync(RoleName, newRoleName, description, privileges, cancellationToken);

    /// <summary>Deletes the role.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes when NetBrain has deleted it.</returns>
    public virtual Task DeleteAsync(CancellationToken cancellationToken = default) => Roles.DeleteAsync(RoleName, cancellationToken);

    /// <summary>Answers the role's name.</summary>
    /// <returns>The name.</returns>
    public override string ToString() => RoleName;
}
