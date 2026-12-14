// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Services;
using Community.NetBrain.Tenants;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Shares automation resources of the working tenant with other tenants (R10.1 and later).</para>
/// <para type="description">Runbook templates, Qapps, data view templates and parsers, or folders of them, by full path such as 'Shared Parsers in Tenant/system'. NetBrain exports them and imports them into each -TargetTenant; existing resources are overwritten unless -NoOverwrite. Writes each resource's status in each tenant.</para>
/// </summary>
[Cmdlet(VerbsCommon.Copy, "NBAutomationResource", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(NetBrainSharedAutomationResource))]
public sealed class CopyNBAutomationResourceCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The resources' full paths; a folder includes its subfolders.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true)]
    [Alias("SourcePath")]
    public string[] Path { get; set; } = [];

    /// <summary><para type="description">The resource type, as NetBrain names it; its documentation lists no values.</para></summary>
    [Parameter(Mandatory = true)]
    public string Type { get; set; } = string.Empty;

    /// <summary><para type="description">The tenants to share with, by name.</para></summary>
    [Parameter(Mandatory = true)]
    public string[] TargetTenant { get; set; } = [];

    /// <summary><para type="description">The shared folder to copy into; the source's own path when left out.</para></summary>
    [Parameter]
    public string? Destination { get; set; }

    /// <summary><para type="description">Whether -Path names folders ($true) or files ($false); both are searched when left out.</para></summary>
    [Parameter]
    public bool? SourceIsFolder { get; set; }

    /// <summary><para type="description">Leaves resources already at the destination as they are.</para></summary>
    [Parameter]
    public SwitchParameter NoOverwrite { get; set; }

    /// <summary><para type="description">Shares the resources these use too, such as a Qapp's parsers.</para></summary>
    [Parameter]
    public SwitchParameter IncludeRelated { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        string paths = string.Join(", ", Path);
        if (!ShouldProcess(string.Join(", ", TargetTenant), "Share " + paths)) return;
        if (Require<NetBrainR11Service>("Copy-NBAutomationResource") is not { } r11) return;
        NetBrainAutomationResource[] resources = [.. Path.Select(p => new NetBrainAutomationResource
        {
            Type = Type,
            SourcePath = p,
            SourceIsFolder = SourceIsFolder,
            DestinationFolder = Destination,
            Overwrite = NoOverwrite.IsPresent ? false : null,
            ImportRelatedResources = IncludeRelated.IsPresent ? true : null,
        })];
        string[] targets = TargetTenant;
        NetBrainR11TenantsClient tenants = r11.Tenants;
        _ = TryWriteEach(ct => tenants.ShareAutomationResourcesAsync(resources, targets, ct), target: paths);
    }
}
