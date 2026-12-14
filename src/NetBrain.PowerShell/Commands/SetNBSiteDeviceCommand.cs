// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Sites;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Replaces the devices of a leaf site.</para>
/// <para type="description">Removes every device the site has and adds the ones given (all the hostnames piped for the site, in one call); an empty list leaves the site without devices. One site transaction for the whole command, committed together or not at all. Supports -WhatIf and -Confirm.</para>
/// </summary>
[Cmdlet(VerbsCommon.Set, "NBSiteDevice", DefaultParameterSetName = "ByPath", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(void))]
public sealed class SetNBSiteDeviceCommand : NetBrainSiteCmdlet
{
    private readonly OrderedDictionary<NetBrainSiteSelector, List<string>> _devices = [];

    /// <summary><para type="description">The site's full path, such as 'My Network/EMEA/Berlin'.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true, ParameterSetName = "ByPath")]
    [Alias("SitePath")]
    public NetBrainSitePath Path { get; set; }

    /// <summary><para type="description">The site's id.</para></summary>
    [Parameter(Mandatory = true, ValueFromPipelineByPropertyName = true, ParameterSetName = "ById")]
    public string SiteId { get; set; } = string.Empty;

    /// <summary><para type="description">The devices' hostnames.</para></summary>
    [Parameter(Mandatory = true, Position = 1, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true)]
    [AllowEmptyCollection]
    public string[] Hostname { get; set; } = [];

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        NetBrainSiteSelector site = ParameterSetName == "ById" ? NetBrainSiteSelector.ById(SiteId) : NetBrainSiteSelector.ByPath(Path);
        if (!ShouldProcess(site.ToString(), "Replace devices with " + string.Join(", ", Hostname))) return;
        if (!_devices.TryGetValue(site, out List<string>? hostnames)) _devices.Add(site, hostnames = []);
        hostnames.AddRange(Hostname.Where(h => !hostnames.Contains(h, StringComparer.OrdinalIgnoreCase)));
    }

    /// <inheritdoc/>
    protected override void EndProcessing()
    {
        // Piped devices are sent in one call per site, in one site transaction for the whole command.
        if (_devices.Count > 0)
        {
            _ = TryChange(Service.Sites, async ct =>
            {
                foreach ((NetBrainSiteSelector site, List<string> hostnames) in _devices) await Service.Sites.ReplaceDevicesAsync(site, hostnames, ct).ConfigureAwait(false);
            }, Server);
        }
        base.EndProcessing();
    }
}
