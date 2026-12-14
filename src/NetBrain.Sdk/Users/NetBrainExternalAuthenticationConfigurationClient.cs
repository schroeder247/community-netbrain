// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Users;

/// <summary>
/// One external authentication configuration, named by its alias: what
/// <see cref="NetBrainExternalAuthenticationClient"/>'s indexer answers, without a call (ADR 0009 §6). Each method is
/// the external authentication client's method for this alias.
/// </summary>
/// <example>
/// <code>
/// NetBrainExternalAuthenticationConfigurationClient ldap = r12.ExternalAuthentication["corp-ldap"];
/// NetBrainExternalAuthentication? configuration = await ldap.FindAsync();
/// </code>
/// </example>
public class NetBrainExternalAuthenticationConfigurationClient
{
    private readonly NetBrainExternalAuthenticationClient? _configurations;

    /// <summary>Initializes a handle for a mock, which overrides the members it uses.</summary>
    protected NetBrainExternalAuthenticationConfigurationClient()
    {
        Name = string.Empty;
    }

    internal NetBrainExternalAuthenticationConfigurationClient(NetBrainExternalAuthenticationClient configurations, string name)
    {
        _configurations = configurations;
        Name = name;
    }

    /// <summary>Gets the configuration's alias.</summary>
    public virtual string Name { get; }

    private NetBrainExternalAuthenticationClient Configurations =>
        _configurations ?? throw new InvalidOperationException("This handle was made for a mock; override the members the test uses.");

    /// <summary>Answers the configuration.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The configuration.</returns>
    /// <exception cref="NetBrainNotFoundException">NetBrain sends no configuration by this alias.</exception>
    public virtual Task<NetBrainExternalAuthentication> GetAsync(CancellationToken cancellationToken = default) => Configurations.GetAsync(Name, cancellationToken);

    /// <summary>Answers the configuration, or <see langword="null"/> when NetBrain sends none by this alias.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The configuration, or <see langword="null"/>.</returns>
    public virtual Task<NetBrainExternalAuthentication?> FindAsync(CancellationToken cancellationToken = default) => Configurations.FindAsync(Name, cancellationToken);

    /// <summary>Deletes the configuration.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes when NetBrain has deleted it.</returns>
    public virtual Task DeleteAsync(CancellationToken cancellationToken = default) => Configurations.DeleteAsync(Name, cancellationToken);

    /// <summary>Answers the alias.</summary>
    /// <returns>The alias.</returns>
    public override string ToString() => Name;
}
