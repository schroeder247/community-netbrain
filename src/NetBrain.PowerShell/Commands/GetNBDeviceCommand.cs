// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Collections;
using System.Globalization;
using System.Management.Automation;
using System.Net;
using Community.NetBrain.Devices;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets devices from NetBrain's inventory, filtered by NetBrain.</para>
/// <para type="description">Devices stream as NetBrain pages them; Select-Object -First stops the paging. -Filter matches attributes (an AND of equalities, such as @{ vendor = 'Cisco'; site = 'My Network/HQ' }); -AllAttributes returns every attribute, customized ones included.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBDevice")]
[OutputType(typeof(NetBrainDevice))]
public sealed class GetNBDeviceCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">Hostnames to match.</para></summary>
    [Parameter(Position = 0, ValueFromPipelineByPropertyName = true)]
    [Alias("Name")]
    public string[]? Hostname { get; set; }

    /// <summary><para type="description">Management IP addresses to match.</para></summary>
    [Parameter(ValueFromPipelineByPropertyName = true)]
    [Alias("Ip", "MgmtIp")]
    public IPAddress[]? ManagementIp { get; set; }

    /// <summary><para type="description">Attribute values to match, all of them.</para></summary>
    [Parameter]
    public Hashtable? Filter { get; set; }

    /// <summary><para type="description">Returns every attribute of each device.</para></summary>
    [Parameter]
    public SwitchParameter AllAttributes { get; set; }

    /// <summary><para type="description">Matches hostnames without regard to case.</para></summary>
    [Parameter]
    public SwitchParameter IgnoreCase { get; set; }

    /// <summary><para type="description">How many devices to ask for per page, 10 to 100: the range NetBrain accepts.</para></summary>
    [Parameter]
    [ValidateRange(NetBrainDeviceQuery.MinimumPageSize, NetBrainDeviceQuery.MaximumPageSize)]
    public int PageSize { get; set; } = 100;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        NetBrainDeviceQuery query = new NetBrainDeviceQuery().WithPageSize(PageSize);
        if (Hostname is { Length: > 0 }) query = query.WithHostname(Hostname);
        if (ManagementIp is { Length: > 0 }) query = query.WithManagementIp(ManagementIp);
        foreach (DictionaryEntry entry in Filter ?? [])
            query = query.WithAttribute(Convert.ToString(entry.Key, CultureInfo.InvariantCulture)!, Convert.ToString(entry.Value, CultureInfo.InvariantCulture) ?? string.Empty);
        if (AllAttributes || Filter is { Count: > 0 }) query = query.WithAllAttributes();
        if (IgnoreCase) query = query.IgnoringCase();
        _ = TryStream(ct => Service.Devices.EnumerateAsync(query, ct), Server);
    }
}
