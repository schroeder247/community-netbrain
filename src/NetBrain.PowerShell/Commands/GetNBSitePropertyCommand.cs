// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Services;
using Community.NetBrain.Sites;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets a site's properties (R11 and later).</para>
/// <para type="description">Region, location, contact, site type, description and customized fields, with the site's path and id, so they pipe into Set-NBSiteProperty. Names the site by full path or by id, or takes sites from Get-NBSite through the pipeline.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBSiteProperty", DefaultParameterSetName = "ByPath")]
[OutputType(typeof(NetBrainSiteProperties))]
public sealed class GetNBSitePropertyCommand : NetBrainServerCmdlet
{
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
        if (Require<NetBrainR11Service>("Get-NBSiteProperty") is not { } r11) return;
        NetBrainSiteSelector site = ParameterSetName == "ById" ? NetBrainSiteSelector.ById(SiteId) : NetBrainSiteSelector.ByPath(Path);
        _ = TryWrite(ct => r11.Sites.GetPropertiesAsync(site, ct), site.ToString());
    }
}
