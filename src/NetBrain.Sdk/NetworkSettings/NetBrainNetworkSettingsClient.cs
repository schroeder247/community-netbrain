// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Http;
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.NetworkSettings;

/// <summary>
/// Adds, changes and deletes network settings: the Telnet/SSH and privilege logins, SNMP credentials, jump boxes and
/// SSH private keys discovery and live access use (Network Setting); every family takes these. Reading them came with
/// R11.1 (<see cref="NetBrainR11NetworkSettingsClient"/>).
/// </summary>
public class NetBrainNetworkSettingsClient
{
    private protected const string SettingsPath = "/V1/CMDB/NetworkSettings";

    private readonly NetBrainTransport? _transport;

    /// <summary>Initializes a client for a mock, which overrides the members it uses.</summary>
    protected NetBrainNetworkSettingsClient()
    {
    }

    internal NetBrainNetworkSettingsClient(NetBrainTransport transport) => _transport = transport;

    private protected NetBrainTransport Transport =>
        _transport ?? throw new InvalidOperationException("This client was made for a mock; override the members the test uses.");

    /// <summary>Adds network settings, at most one of each kind (<c>POST /V1/CMDB/NetworkSettings</c>).</summary>
    /// <param name="settings">The settings, each named by a new alias.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    public virtual Task CreateAsync(NetBrainNetworkSettingsChange settings, CancellationToken cancellationToken = default) =>
        Transport.SendAsync(NetBrainRequest.Post(SettingsPath).Body(Body(settings), NetworkSettingsJsonContext.Default.NetworkSettingsRequest), cancellationToken);

    /// <summary>Changes network settings named by their aliases; what is <see langword="null"/> is not sent (<c>PUT /V1/CMDB/NetworkSettings</c>).</summary>
    /// <param name="settings">The settings, each named by its alias.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    public virtual Task UpdateAsync(NetBrainNetworkSettingsChange settings, CancellationToken cancellationToken = default) =>
        Transport.SendAsync(NetBrainRequest.Put(SettingsPath).Body(Body(settings), NetworkSettingsJsonContext.Default.NetworkSettingsRequest), cancellationToken);

    /// <summary>Deletes a network setting (<c>DELETE /V1/CMDB/NetworkSettings</c>).</summary>
    /// <param name="kind">The setting's kind.</param>
    /// <param name="aliasName">The setting's alias.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    /// <remarks>
    /// The setting is named in a JSON body, as both examples send it; the page's own text says the call has no body and
    /// takes query parameters, which it then lists as objects (docs/upstream-defects.md, NB-API-069).
    /// </remarks>
    public virtual Task DeleteAsync(NetBrainNetworkSettingKind kind, string aliasName, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(aliasName);
        NetworkSettingsRequest body = NetworkSettingsRequest.Naming(kind, aliasName);
        return Transport.SendAsync(NetBrainRequest.Delete(SettingsPath).Body(body, NetworkSettingsJsonContext.Default.NetworkSettingsRequest), cancellationToken);
    }

    private static NetworkSettingsRequest Body(NetBrainNetworkSettingsChange settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        string?[] aliases = [settings.TelnetLogin?.Alias, settings.PrivilegeLogin?.Alias, settings.Snmp?.Alias, settings.JumpBox?.Alias, settings.PrivateKey?.Alias];
        bool[] given = [settings.TelnetLogin is not null, settings.PrivilegeLogin is not null, settings.Snmp is not null, settings.JumpBox is not null, settings.PrivateKey is not null];
        if (!given.Any(static g => g)) throw new ArgumentException("Give at least one network setting.", nameof(settings));
        for (int i = 0; i < given.Length; i++)
        {
            if (given[i] && string.IsNullOrWhiteSpace(aliases[i])) throw new ArgumentException("Every network setting needs its alias.", nameof(settings));
        }
        return NetworkSettingsRequest.From(settings);
    }
}
