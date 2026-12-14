// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Users;

/// <summary>
/// One device access policy of the current domain, named by its name: what
/// <see cref="NetBrainDeviceAccessPoliciesClient"/>'s indexer answers, without a call (ADR 0009 §6). Each method is the
/// policies client's method for this name.
/// </summary>
/// <example>
/// <code>
/// NetBrainDeviceAccessPolicyClient boston = netbrain.DeviceAccessPolicies["Boston"];
/// IReadOnlyList&lt;NetBrainUserReference&gt; holders = await boston.GetPolicyUsersAsync();
/// </code>
/// </example>
public class NetBrainDeviceAccessPolicyClient
{
    private readonly NetBrainDeviceAccessPoliciesClient? _policies;

    /// <summary>Initializes a handle for a mock, which overrides the members it uses.</summary>
    protected NetBrainDeviceAccessPolicyClient()
    {
        Name = string.Empty;
    }

    internal NetBrainDeviceAccessPolicyClient(NetBrainDeviceAccessPoliciesClient policies, string name)
    {
        _policies = policies;
        Name = name;
    }

    /// <summary>Gets the policy name.</summary>
    public virtual string Name { get; }

    private NetBrainDeviceAccessPoliciesClient Policies =>
        _policies ?? throw new InvalidOperationException("This handle was made for a mock; override the members the test uses.");

    /// <summary>Answers the policy.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The policy.</returns>
    /// <exception cref="NetBrainNotFoundException">The current domain has no policy by this name.</exception>
    public virtual Task<NetBrainDeviceAccessPolicy> GetAsync(CancellationToken cancellationToken = default) => Policies.GetAsync(Name, cancellationToken);

    /// <summary>Answers the policy, or <see langword="null"/> when the current domain has none by this name.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The policy, or <see langword="null"/>.</returns>
    public virtual Task<NetBrainDeviceAccessPolicy?> FindAsync(CancellationToken cancellationToken = default) => Policies.FindAsync(Name, cancellationToken);

    /// <summary>Answers the users of the current domain who hold the policy.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The users, by name and authentication server.</returns>
    public virtual Task<IReadOnlyList<NetBrainUserReference>> GetPolicyUsersAsync(CancellationToken cancellationToken = default) =>
        Policies.GetPolicyUsersAsync(Name, cancellationToken);

    /// <summary>Deletes the policy.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes when NetBrain has deleted it.</returns>
    public virtual Task DeleteAsync(CancellationToken cancellationToken = default) => Policies.DeleteAsync(Name, cancellationToken);

    /// <summary>Answers the policy name.</summary>
    /// <returns>The name.</returns>
    public override string ToString() => Name;
}
