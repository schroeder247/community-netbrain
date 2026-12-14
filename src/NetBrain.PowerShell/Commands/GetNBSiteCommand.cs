// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Sites;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets a site, or every site under it.</para>
/// <para type="description">Names the site by full path or by id; the root site, My Network, when neither is given. With -Recurse, answers every site under a container site (NetBrain's child sites), each with the ids of its own children.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBSite", DefaultParameterSetName = "ByPath")]
[OutputType(typeof(NetBrainSite))]
public sealed class GetNBSiteCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The site's full path, such as 'My Network/EMEA/Berlin'.</para></summary>
    [Parameter(Position = 0, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true, ParameterSetName = "ByPath")]
    [Alias("SitePath")]
    public NetBrainSitePath Path { get; set; } = NetBrainSitePath.Root;

    /// <summary><para type="description">The site's id.</para></summary>
    [Parameter(Mandatory = true, ValueFromPipelineByPropertyName = true, ParameterSetName = "ById")]
    public string SiteId { get; set; } = string.Empty;

    /// <summary><para type="description">Answers every site under the site instead of the site itself.</para></summary>
    [Parameter]
    public SwitchParameter Recurse { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        NetBrainSiteSelector site = ParameterSetName == "ById" ? NetBrainSiteSelector.ById(SiteId) : NetBrainSiteSelector.ByPath(Path);
        _ = Recurse.IsPresent
            ? TryWriteEach(ct => Service.Sites.GetChildSitesAsync(site, ct), target: site.ToString())
            : TryWrite(ct => Service.Sites.GetAsync(site, ct), site.ToString());
    }
}
