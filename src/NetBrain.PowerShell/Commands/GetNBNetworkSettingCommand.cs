// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.NetworkSettings;
using Community.NetBrain.Services;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets network settings, with how many devices use each (R11.1 and later).</para>
/// <para type="description">From R12.3 every kind is listed, front servers included; R11.1 to R12.1 list the Telnet/SSH logins alone. -Kind and -Alias (wildcards allowed) filter. Secret fields are never printed.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBNetworkSetting")]
[OutputType(typeof(NetBrainNetworkSetting))]
public sealed class GetNBNetworkSettingCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">Only settings of this kind.</para></summary>
    [Parameter(Position = 0)]
    public NetBrainNetworkSettingKind? Kind { get; set; }

    /// <summary><para type="description">Only settings of this alias; wildcards allowed.</para></summary>
    [Parameter(Position = 1)]
    [SupportsWildcards]
    public string? Alias { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        WildcardPattern? pattern = Alias is null ? null : new WildcardPattern(Alias, WildcardOptions.IgnoreCase);
        NetBrainNetworkSettingKind? kind = Kind;
        bool Keep(NetBrainNetworkSetting s) => (kind is null || s.Kind == kind) && (pattern?.IsMatch(s.Alias) ?? true);
        if (Service is NetBrainR12Service r12)
        {
            _ = TryWriteEach(async ct =>
            {
                try
                {
                    return await r12.NetworkSettings.GetAllAsync(ct).ConfigureAwait(false);
                }
                catch (NetBrainApiException missing) when (missing.HttpStatus == 404 && kind is null or NetBrainNetworkSettingKind.TelnetLogin)
                {
                    // The list of every setting arrived in R12.3; R12 and R12.1 have the Telnet/SSH logins alone.
                    return await r12.NetworkSettings.GetTelnetLoginsAsync(cancellationToken: ct).ConfigureAwait(false);
                }
            }, Keep, Server);
            return;
        }
        if (kind is not (null or NetBrainNetworkSettingKind.TelnetLogin) && Require<NetBrainR12Service>("Get-NBNetworkSetting -Kind " + kind) is null) return;
        if (Require<NetBrainR11Service>("Get-NBNetworkSetting") is not { } r11) return;
        _ = TryWriteEach(ct => r11.NetworkSettings.GetTelnetLoginsAsync(cancellationToken: ct), Keep, Server);
    }
}
