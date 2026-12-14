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
/// <para type="synopsis">Sets a leaf site's dynamic search criteria (R11.1a and later).</para>
/// <para type="description">Replaces the criteria the site had. Each condition names a device field (Schema), an Operator and an Expression, as a hashtable such as @{ Schema = 'subType'; Operator = 'Matches'; Expression = 'rootType' }; -Expression combines them as A, B, C, ... in order. The matching devices join the site when NetBrain rebuilds it: add -Rebuild. All the sites of one command are changed in one site transaction, committed together or not at all. Supports -WhatIf and -Confirm.</para>
/// </summary>
[Cmdlet(VerbsCommon.Set, "NBSiteDynamicSearch", DefaultParameterSetName = "ByPath", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(void))]
public sealed class SetNBSiteDynamicSearchCommand : NetBrainSiteCmdlet
{
    private readonly List<(NetBrainSiteSelector Site, NetBrainSiteDynamicSearch Search)> _searches = [];

    /// <summary><para type="description">The leaf site's full path, such as 'My Network/EMEA/Berlin'.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true, ParameterSetName = "ByPath")]
    [Alias("SitePath")]
    public NetBrainSitePath Path { get; set; }

    /// <summary><para type="description">The leaf site's id.</para></summary>
    [Parameter(Mandatory = true, ValueFromPipelineByPropertyName = true, ParameterSetName = "ById")]
    public string SiteId { get; set; } = string.Empty;

    /// <summary><para type="description">How the conditions combine, naming them A, B, C, ... in order, such as 'A and (B or C)'.</para></summary>
    [Parameter(Mandatory = true, Position = 1)]
    public string Expression { get; set; } = string.Empty;

    /// <summary><para type="description">The conditions.</para></summary>
    [Parameter(Mandatory = true, Position = 2)]
    [NetBrainRecordTransformation(typeof(NetBrainSiteSearchCondition))]
    public NetBrainSiteSearchCondition[] Condition { get; set; } = [];

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        NetBrainSiteSelector site = ParameterSetName == "ById" ? NetBrainSiteSelector.ById(SiteId) : NetBrainSiteSelector.ByPath(Path);
        if (ShouldProcess(site.ToString(), "Set dynamic search criteria '" + Expression + "'")) _searches.Add((site, new NetBrainSiteDynamicSearch { Expression = Expression, Conditions = Condition }));
    }

    /// <inheritdoc/>
    protected override void EndProcessing()
    {
        if (_searches.Count > 0 && Require<NetBrainR11Service>("Set-NBSiteDynamicSearch") is { } r11)
        {
            _ = TryChange(r11.Sites, async ct =>
            {
                foreach ((NetBrainSiteSelector site, NetBrainSiteDynamicSearch search) in _searches)
                    await r11.Sites.SetDynamicSearchAsync(site, search, ct).ConfigureAwait(false);
            }, Server);
        }
        base.EndProcessing();
    }
}
