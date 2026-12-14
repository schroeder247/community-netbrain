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
/// <para type="synopsis">Changes a device access policy of the current domain.</para>
/// <para type="description">NetBrain takes the whole policy on every change: what is not given is read from the server first and sent as it is. -SiteId, -SitePath or -AllDevices changes which devices it covers.</para>
/// </summary>
[Cmdlet(VerbsCommon.Set, "NBDeviceAccessPolicy", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium, DefaultParameterSetName = KeepScopeSet)]
[OutputType(typeof(void))]
public sealed class SetNBDeviceAccessPolicyCommand : NetBrainServerCmdlet
{
    private const string KeepScopeSet = "KeepScope";
    private const string AllDevicesSet = "AllDevices";
    private const string SiteIdSet = "SiteId";
    private const string SitePathSet = "SitePath";

    /// <summary><para type="description">The policy name.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    [Alias("PolicyName")]
    public string Name { get; set; } = string.Empty;

    /// <summary><para type="description">A new name.</para></summary>
    [Parameter]
    public string? NewName { get; set; }

    /// <summary><para type="description">What the policy allows from now on.</para></summary>
    [Parameter]
    public NetBrainDeviceAccessPrivilege[]? Privilege { get; set; }

    /// <summary><para type="description">A new description.</para></summary>
    [Parameter]
    public string? Description { get; set; }

    /// <summary><para type="description">The policy covers every device from now on.</para></summary>
    [Parameter(Mandatory = true, ParameterSetName = AllDevicesSet)]
    public SwitchParameter AllDevices { get; set; }

    /// <summary><para type="description">The ids of the sites whose devices the policy covers from now on.</para></summary>
    [Parameter(Mandatory = true, ParameterSetName = SiteIdSet)]
    public string[] SiteId { get; set; } = [];

    /// <summary><para type="description">The paths of the sites whose devices the policy covers from now on.</para></summary>
    [Parameter(Mandatory = true, ParameterSetName = SitePathSet)]
    public NetBrainSitePath[] SitePath { get; set; } = [];

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (!ShouldProcess(Name, NewName is null ? "Update device access policy" : "Update device access policy and rename it to " + NewName)) return;
        string name = Name, set = ParameterSetName;
        string? newName = NewName, description = Description;
        NetBrainDeviceAccessPrivilege[]? privileges = Privilege;
        string[] siteIds = SiteId;
        NetBrainSitePath[] sitePaths = SitePath;
        NetBrainDeviceAccessPoliciesClient policies = Service.DeviceAccessPolicies;
        _ = TryRun(async ct =>
        {
            NetBrainDeviceAccessPolicy current = await policies.GetAsync(name, ct).ConfigureAwait(false);
            NetBrainDeviceAccessPolicyDefinition policy = new()
            {
                Name = current.Name,
                Privileges = privileges ?? current.Privileges,
                Description = description ?? current.Description,
                SiteIds = set switch
                {
                    SiteIdSet => siteIds,
                    KeepScopeSet when current.Scope is { Type: NetBrainDeviceAccessScopeType.Sites } scope => scope.SiteIds,
                    _ => null,
                },
                SitePaths = set == SitePathSet ? sitePaths : null,
            };
            await policies.UpdateAsync(policy, newName, ct).ConfigureAwait(false);
        }, name);
    }
}
