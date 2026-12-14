// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using Community.NetBrain.Http;
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.NetworkSettings;

/// <summary>
/// The network setting calls from R12: R11.1's, with every setting of every kind listed (R12.3 and later) and a CLI
/// login's password changed wherever it is used.
/// </summary>
public class NetBrainR12NetworkSettingsClient : NetBrainR11NetworkSettingsClient
{
    /// <summary>Initializes a client for a mock, which overrides the members it uses.</summary>
    protected NetBrainR12NetworkSettingsClient()
    {
    }

    internal NetBrainR12NetworkSettingsClient(NetBrainTransport transport)
        : base(transport)
    {
    }

    /// <summary>
    /// Answers every network setting of every kind, front servers included (<c>GET /V1/CMDB/NetworkSettings/All</c>,
    /// R12.3 and later).
    /// </summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The settings, kind by kind.</returns>
    /// <remarks>
    /// The lists are read from <c>settings</c>, as the example answers them, or from the reply's top level, where the
    /// page's table puts them (docs/upstream-defects.md, NB-API-069).
    /// </remarks>
    public virtual Task<IReadOnlyList<NetBrainNetworkSetting>> GetAllAsync(CancellationToken cancellationToken = default) =>
        Transport.SendAsync(NetBrainRequest.Get(SettingsPath + "/All"), NetworkSettingsJsonContext.Default.NetworkSettingsEnvelope, static reply =>
        {
            List<NetBrainNetworkSetting> settings = [];
            IEnumerable<KeyValuePair<string, JsonElement>> lists = reply.Settings is { ValueKind: JsonValueKind.Object } wrapped
                ? wrapped.EnumerateObject().Select(static p => new KeyValuePair<string, JsonElement>(p.Name, p.Value))
                : reply.Rest ?? [];
            foreach ((string name, JsonElement list) in lists)
            {
                if (list.ValueKind != JsonValueKind.Array || !NetworkSettingReader.Lists.TryGetValue(name, out NetBrainNetworkSettingKind kind)) continue;
                foreach (JsonElement item in list.EnumerateArray()) settings.Add(NetworkSettingReader.Read(kind, item));
            }
            return (IReadOnlyList<NetBrainNetworkSetting>)settings;
        }, cancellationToken);

    /// <summary>
    /// Changes the password of a CLI login account in every Telnet/SSH login that uses it
    /// (<c>PUT /V3/CMDB/NetworkSettings/CLILoginCredential</c>).
    /// </summary>
    /// <param name="userName">The account's user name.</param>
    /// <param name="password">The new password; a secret, sent and never logged.</param>
    /// <param name="updateLockedSettings">Whether devices whose CLI and SNMP settings are locked change too; NetBrain leaves them as they are by default.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    public virtual Task UpdateCliLoginCredentialAsync(string userName, string password, bool? updateLockedSettings = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userName);
        ArgumentException.ThrowIfNullOrEmpty(password);
        CliLoginCredentialRequest body = new(userName, password, updateLockedSettings);
        return Transport.SendAsync(NetBrainRequest.Put("/V3/CMDB/NetworkSettings/CLILoginCredential").Body(body, NetworkSettingsJsonContext.Default.CliLoginCredentialRequest), cancellationToken);
    }
}
