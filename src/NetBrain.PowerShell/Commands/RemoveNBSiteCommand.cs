// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Sites;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Deletes sites, and every site under them.</para>
/// <para type="description">Names each site by full path or by id, or takes sites from Get-NBSite through the pipeline. All the sites of one command are deleted in one site transaction, committed together or not at all. Asks for confirmation unless -Confirm:$false.</para>
/// </summary>
[Cmdlet(VerbsCommon.Remove, "NBSite", DefaultParameterSetName = "ByPath", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.High)]
[OutputType(typeof(void))]
public sealed class RemoveNBSiteCommand : NetBrainSiteCmdlet
{
    private readonly List<NetBrainSiteSelector> _sites = [];

    /// <summary><para type="description">The site's full path, such as 'My Network/EMEA/Berlin'.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true, ParameterSetName = "ByPath")]
    [Alias("SitePath")]
    public NetBrainSitePath Path { get; set; }

    /// <summary><para type="description">The site's id.</para></summary>
    [Parameter(Mandatory = true, ValueFromPipelineByPropertyName = true, ParameterSetName = "ById")]
    public string SiteId { get; set; } = string.Empty;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        NetBrainSiteSelector site = ParameterSetName == "ById" ? NetBrainSiteSelector.ById(SiteId) : NetBrainSiteSelector.ByPath(Path);
        if (ShouldProcess(site.ToString(), "Delete site and every site under it")) _sites.Add(site);
    }

    /// <inheritdoc/>
    protected override void EndProcessing()
    {
        if (_sites.Count > 0)
        {
            _ = TryChange(Service.Sites, async ct =>
            {
                foreach (NetBrainSiteSelector site in _sites) await Service.Sites.DeleteAsync(site, ct).ConfigureAwait(false);
            }, Server);
        }
        base.EndProcessing();
    }
}
