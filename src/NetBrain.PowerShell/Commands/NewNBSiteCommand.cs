// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Sites;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Creates sites.</para>
/// <para type="description">By full path: leaf sites, which hold devices, or container sites with -Container. A parent that does not exist is created as a container site. All the sites of one command are created in one site transaction, committed together or not at all. Supports -WhatIf and -Confirm.</para>
/// </summary>
[Cmdlet(VerbsCommon.New, "NBSite", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Low)]
[OutputType(typeof(void))]
public sealed class NewNBSiteCommand : NetBrainSiteCmdlet
{
    private readonly List<NetBrainSiteDefinition> _sites = [];

    /// <summary><para type="description">The new sites' full paths, such as 'My Network/EMEA/Berlin'.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true)]
    [Alias("SitePath")]
    public NetBrainSitePath[] Path { get; set; } = [];

    /// <summary><para type="description">Creates container sites, which hold other sites, instead of leaf sites.</para></summary>
    [Parameter]
    public SwitchParameter Container { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        foreach (NetBrainSitePath path in Path)
        {
            if (ShouldProcess(path.ToString(), Container.IsPresent ? "Create container site" : "Create leaf site")) _sites.Add(new NetBrainSiteDefinition { Path = path, IsContainer = Container.IsPresent });
        }
    }

    /// <inheritdoc/>
    protected override void EndProcessing()
    {
        if (_sites.Count > 0) _ = TryChange(Service.Sites, ct => Service.Sites.CreateAsync(_sites, ct), Server);
        base.EndProcessing();
    }
}
