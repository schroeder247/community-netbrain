// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using System.Net;
using System.Security;
using Community.NetBrain.Discovery;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Adds seed addresses to a discovery task.</para>
/// <para type="description">Optionally with the credentials to reach them; secrets are taken as PSCredential and SecureString and never written out.</para>
/// </summary>
[Cmdlet(VerbsCommon.Add, "NBDiscoverySeed", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(void))]
public sealed class AddNBDiscoverySeedCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The task, by name or id.</para></summary>
    [Parameter(Mandatory = true, Position = 0)]
    [Alias("Name", "Id")]
    public string Task { get; set; } = string.Empty;

    /// <summary><para type="description">Management addresses or subnets.</para></summary>
    [Parameter(Mandatory = true, Position = 1, ValueFromPipelineByPropertyName = true)]
    [Alias("Ip", "MgmtIp")]
    public string[] ManagementIp { get; set; } = [];

    /// <summary><para type="description">How to reach the command line; SNMP when left out.</para></summary>
    [Parameter]
    public NetBrainCliType? CliType { get; set; }

    /// <summary><para type="description">The device login.</para></summary>
    [Parameter]
    public PSCredential? Credential { get; set; }

    /// <summary><para type="description">The privilege-mode login.</para></summary>
    [Parameter]
    public PSCredential? PrivilegeCredential { get; set; }

    /// <summary><para type="description">The SNMP community.</para></summary>
    [Parameter]
    public SecureString? SnmpCommunity { get; set; }

    /// <summary><para type="description">The front server or front server group that reaches the devices.</para></summary>
    [Parameter]
    public string? FrontServer { get; set; }

    /// <summary><para type="description">Uses only the credentials given here.</para></summary>
    [Parameter]
    public SwitchParameter DesignatedCredentials { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (!ShouldProcess(Task, "Add seeds " + string.Join(", ", ManagementIp))) return;
        NetBrainDiscoverySeed[] seeds = [.. ManagementIp.Select(ip => new NetBrainDiscoverySeed
        {
            ManagementIp = ip,
            CliType = CliType,
            UserName = Credential?.UserName,
            Password = Credential?.GetNetworkCredential().Password,
            PrivilegeUserName = PrivilegeCredential?.UserName,
            PrivilegePassword = PrivilegeCredential?.GetNetworkCredential().Password,
            SnmpCommunity = SnmpCommunity is null ? null : new NetworkCredential(string.Empty, SnmpCommunity).Password,
            FrontServerOrGroupId = FrontServer,
            DesignatedCredentials = DesignatedCredentials ? true : null,
        })];
        _ = TryRun(ct => Service.Discovery.AddSeedsAsync(Task, seeds, ct), Task);
    }
}
