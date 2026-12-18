// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.NetworkSettings;
using Community.NetBrain.Services;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets how many devices use a Telnet/SSH login, and which (R11.1a and later).</para>
/// <para type="description">Names the login by alias, or takes logins from Get-NBNetworkSetting through the pipeline. -Refresh has NetBrain recount every login's devices first, since the count is kept, not computed on each call.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBNetworkSettingUsage")]
[OutputType(typeof(NetBrainTelnetLoginUsage))]
public sealed class GetNBNetworkSettingUsageCommand : NetBrainServerCmdlet
{
    private bool _refreshed;

    /// <summary><para type="description">The Telnet/SSH login's alias.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    [Alias("Name")]
    public string Alias { get; set; } = string.Empty;

    /// <summary><para type="description">Has NetBrain recount the devices of every login first, once for the whole pipeline.</para></summary>
    [Parameter]
    public SwitchParameter Refresh { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (Require<NetBrainR11Service>("Get-NBNetworkSettingUsage") is not { } r11) return;
        string alias = Alias;
        NetBrainR11NetworkSettingsClient settings = r11.NetworkSettings;
        if (Refresh && !_refreshed)
        {
            if (!TryRun(ct => settings.RefreshTelnetLoginCountsAsync(ct))) return;
            _refreshed = true;
        }
        _ = TryWrite(ct => settings.GetTelnetLoginUsageAsync(alias, ct), alias);
    }
}
