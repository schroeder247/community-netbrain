// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Net;
using System.Text.Json;
using Community.NetBrain.Devices;
using Community.NetBrain.Services;
using Community.NetBrain.Sites;

namespace Community.NetBrain.Samples;

/// <summary>Lesson 2: reading devices and sites, and what the records carry.</summary>
internal static class ReadingData
{
    internal static async Task FilterAsync(NetBrainService netbrain)
    {
        #region filter
        // The predicate becomes NetBrain's own filter: nothing is fetched to be thrown away.
        NetBrainSitePath hq = new("My Network/US/HQ");
        await foreach (NetBrainDevice device in netbrain.Devices.EnumerateAsync(d => d.Vendor == "Cisco" && d.Site == hq))
        {
            Console.WriteLine($"{device.Hostname} {device.ManagementIp}");
        }
        #endregion
    }

    internal static async Task QueryAsync(NetBrainService netbrain)
    {
        #region query
        NetBrainDeviceQuery query = new NetBrainDeviceQuery()
            .WithHostname("core1", "core2")
            .WithAttribute("model", "ISR4451");

        int seen = 0;
        await foreach (NetBrainDevice device in netbrain.Devices.EnumerateAsync(query))
        {
            // Pages are read as you go: stopping early stops the paging.
            if (++seen > 10) break;
            Console.WriteLine(device.Hostname);
        }
        #endregion
    }

    internal static async Task HandlesAsync(NetBrainService netbrain)
    {
        #region handles
        // An indexer makes a handle without a call; its methods make the calls, for that one device.
        NetBrainDeviceClient core1 = netbrain.Devices["core1"];
        NetBrainDevice device = await core1.GetAsync();
        NetBrainDevice? spare = await netbrain.Devices["core9"].FindAsync();

        // Values have the BCL's types: an IPAddress and a site path, not text.
        IPAddress? management = device.ManagementIp;
        NetBrainSitePath site = device.Site;
        Console.WriteLine($"{device.Hostname} {management} in {site.Name} (under {site.Parent}); core9 {(spare is null ? "is absent" : "is there")}");
        #endregion
    }

    internal static async Task SitesAsync(NetBrainService netbrain)
    {
        #region sites
        NetBrainSiteClient hq = netbrain.Sites["My Network/US/HQ"];
        NetBrainSite site = await hq.GetAsync();
        IReadOnlyList<NetBrainDevice> devices = await hq.GetDevicesAsync();
        Console.WriteLine($"{site.Path}: {devices.Count} devices");

        // An area method takes a selector, for a site known by id or a list of sites.
        IReadOnlyList<NetBrainSite> children = await netbrain.Sites.GetChildSitesAsync(NetBrainSiteSelector.ById(site.Id));
        Console.WriteLine($"{children.Count} child sites");
        #endregion
    }

    internal static void Extra(NetBrainDevice device)
    {
        #region extra
        // Common attributes are properties; every other attribute, customized ones included, is kept as NetBrain sent it.
        Console.WriteLine($"{device.Hostname}: {device.Vendor} {device.Model}, serial {device.SerialNumber}");
        if (device.Attributes.TryGetValue("rackPosition", out JsonElement rack))
        {
            Console.WriteLine(rack.ToString());
        }
        #endregion
    }
}
