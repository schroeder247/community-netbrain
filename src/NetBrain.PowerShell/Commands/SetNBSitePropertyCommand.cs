// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Collections;
using System.Globalization;
using System.Management.Automation;
using System.Text.Json;
using Community.NetBrain.Services;
using Community.NetBrain.Sites;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Sets a site's properties (R11 and later).</para>
/// <para type="description">Changes only the properties given: the command reads the site's properties and writes them back with those changed, so the others stay as they are (an empty string clears one). -CustomizedInfo changes the customized fields it names and keeps the rest. All the sites of one command are changed in one site transaction, committed together or not at all. Supports -WhatIf and -Confirm.</para>
/// </summary>
[Cmdlet(VerbsCommon.Set, "NBSiteProperty", DefaultParameterSetName = "ByPath", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(void))]
public sealed class SetNBSitePropertyCommand : NetBrainSiteCmdlet
{
    private readonly List<(NetBrainSiteSelector Site, NetBrainSiteProperties Changes)> _changes = [];

    /// <summary><para type="description">The site's full path, such as 'My Network/EMEA/Berlin'.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true, ParameterSetName = "ByPath")]
    [Alias("SitePath")]
    public NetBrainSitePath Path { get; set; }

    /// <summary><para type="description">The site's id.</para></summary>
    [Parameter(Mandatory = true, ValueFromPipelineByPropertyName = true, ParameterSetName = "ById")]
    public string SiteId { get; set; } = string.Empty;

    /// <summary><para type="description">The region.</para></summary>
    [Parameter(ValueFromPipelineByPropertyName = true)]
    public string? Region { get; set; }

    /// <summary><para type="description">The location or address.</para></summary>
    [Parameter(ValueFromPipelineByPropertyName = true)]
    public string? Location { get; set; }

    /// <summary><para type="description">The number of employees at the site.</para></summary>
    [Parameter(ValueFromPipelineByPropertyName = true)]
    public int? EmployeeCount { get; set; }

    /// <summary><para type="description">The name of the site's administrative contact.</para></summary>
    [Parameter(ValueFromPipelineByPropertyName = true)]
    public string? ContactName { get; set; }

    /// <summary><para type="description">The contact's phone number.</para></summary>
    [Parameter(ValueFromPipelineByPropertyName = true)]
    public string? Phone { get; set; }

    /// <summary><para type="description">The contact's email address.</para></summary>
    [Parameter(ValueFromPipelineByPropertyName = true)]
    public string? Email { get; set; }

    /// <summary><para type="description">What the site is: Headquarter, Data Center, Regional Office or Disaster Recovery.</para></summary>
    [Parameter(ValueFromPipelineByPropertyName = true)]
    public string? SiteType { get; set; }

    /// <summary><para type="description">The description.</para></summary>
    [Parameter(ValueFromPipelineByPropertyName = true)]
    public string? Description { get; set; }

    /// <summary><para type="description">Customized fields to set, by name; the site's other customized fields are kept.</para></summary>
    [Parameter]
    public Hashtable? CustomizedInfo { get; set; }

    /// <summary><para type="description">Container or Leaf: needed only when a container site and a leaf site share the path.</para></summary>
    [Parameter]
    [ValidateSet("Container", "Leaf")]
    public NetBrainSiteType? Category { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        NetBrainSiteSelector site = ParameterSetName == "ById" ? NetBrainSiteSelector.ById(SiteId) : NetBrainSiteSelector.ByPath(Path);
        if (!ShouldProcess(site.ToString(), "Set site properties")) return;
        _changes.Add((site, new NetBrainSiteProperties
        {
            Region = Region,
            Location = Location,
            EmployeeCount = EmployeeCount,
            ContactName = ContactName,
            Phone = Phone,
            Email = Email,
            SiteType = SiteType,
            Description = Description,
            CustomizedInfo = CustomizedInfo?.Cast<DictionaryEntry>().ToDictionary(
                e => Convert.ToString(e.Key, CultureInfo.InvariantCulture) ?? string.Empty,
                e => JsonElement.Parse(NetBrainPowerShellJson.ToJson(e.Value)), StringComparer.Ordinal),
        }));
    }

    /// <inheritdoc/>
    protected override void EndProcessing()
    {
        if (_changes.Count > 0 && Require<NetBrainR11Service>("Set-NBSiteProperty") is { } r11)
        {
            _ = TryChange(r11.Sites, async ct =>
            {
                foreach ((NetBrainSiteSelector site, NetBrainSiteProperties changes) in _changes)
                {
                    NetBrainSiteProperties current = await r11.Sites.GetPropertiesAsync(site, ct).ConfigureAwait(false);
                    await r11.Sites.SetPropertiesAsync(site, Merge(current, changes), Category, ct).ConfigureAwait(false);
                }
            }, Server);
        }
        base.EndProcessing();
    }

    private static NetBrainSiteProperties Merge(NetBrainSiteProperties current, NetBrainSiteProperties changes) => current with
    {
        Region = changes.Region ?? current.Region,
        Location = changes.Location ?? current.Location,
        EmployeeCount = changes.EmployeeCount ?? current.EmployeeCount,
        ContactName = changes.ContactName ?? current.ContactName,
        Phone = changes.Phone ?? current.Phone,
        Email = changes.Email ?? current.Email,
        SiteType = changes.SiteType ?? current.SiteType,
        Description = changes.Description ?? current.Description,
        CustomizedInfo = changes.CustomizedInfo is null ? current.CustomizedInfo : new Dictionary<string, JsonElement>(
            (current.CustomizedInfo ?? new Dictionary<string, JsonElement>()).Where(f => !changes.CustomizedInfo.ContainsKey(f.Key)).Concat(changes.CustomizedInfo),
            StringComparer.Ordinal),
    };
}
