// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Sites;
using Community.NetBrain.Users;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Creates a device access policy in the current domain.</para>
/// <para type="description">The policy covers every device unless -SiteId or -SitePath names its sites.</para>
/// </summary>
[Cmdlet(VerbsCommon.New, "NBDeviceAccessPolicy", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium, DefaultParameterSetName = AllDevicesSet)]
[OutputType(typeof(void))]
public sealed class NewNBDeviceAccessPolicyCommand : NetBrainServerCmdlet
{
    private const string AllDevicesSet = "AllDevices";
    private const string SiteIdSet = "SiteId";
    private const string SitePathSet = "SitePath";

    /// <summary><para type="description">The policy name.</para></summary>
    [Parameter(Mandatory = true, Position = 0)]
    [Alias("PolicyName")]
    public string Name { get; set; } = string.Empty;

    /// <summary><para type="description">What the policy allows on its devices: ViewData, ExecuteNetworkChange or both.</para></summary>
    [Parameter(Mandatory = true, Position = 1)]
    public NetBrainDeviceAccessPrivilege[] Privilege { get; set; } = [];

    /// <summary><para type="description">The description.</para></summary>
    [Parameter]
    public string? Description { get; set; }

    /// <summary><para type="description">The ids of the sites whose devices the policy covers.</para></summary>
    [Parameter(Mandatory = true, ParameterSetName = SiteIdSet)]
    public string[] SiteId { get; set; } = [];

    /// <summary><para type="description">The paths of the sites whose devices the policy covers, such as 'My Network/Boston'.</para></summary>
    [Parameter(Mandatory = true, ParameterSetName = SitePathSet)]
    public NetBrainSitePath[] SitePath { get; set; } = [];

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (!ShouldProcess(Name, "Create device access policy")) return;
        NetBrainDeviceAccessPolicyDefinition policy = new()
        {
            Name = Name,
            Privileges = Privilege,
            Description = Description,
            SiteIds = ParameterSetName == SiteIdSet ? SiteId : null,
            SitePaths = ParameterSetName == SitePathSet ? SitePath : null,
        };
        NetBrainDeviceAccessPoliciesClient policies = Service.DeviceAccessPolicies;
        _ = TryRun(ct => policies.CreateAsync(policy, ct), policy.Name);
    }
}
