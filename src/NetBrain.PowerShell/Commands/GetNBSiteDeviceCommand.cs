// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Devices;
using Community.NetBrain.Sites;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets the devices of a leaf site.</para>
/// <para type="description">Names the site by full path or by id, or takes sites from Get-NBSite through the pipeline. NetBrain refuses the root and container sites.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBSiteDevice", DefaultParameterSetName = "ByPath")]
[OutputType(typeof(NetBrainDevice))]
public sealed class GetNBSiteDeviceCommand : NetBrainServerCmdlet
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
        NetBrainSiteSelector site = ParameterSetName == "ById" ? NetBrainSiteSelector.ById(SiteId) : NetBrainSiteSelector.ByPath(Path);
        _ = TryWriteEach(ct => Service.Sites.GetDevicesAsync(site, ct), target: site.ToString());
    }
}
