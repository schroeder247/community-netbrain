// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Runtime.CompilerServices;
using System.Text.Json;
using Community.NetBrain.Devices;
using Community.NetBrain.Services;

namespace Community.NetBrain.Samples;

#region code
/// <summary>The code under test: it takes a client, as an application would from its container.</summary>
internal static class Inventory
{
    internal static async Task<int> CountVendorAsync(NetBrainClient client, string vendor, CancellationToken cancellationToken = default)
    {
        NetBrainService netbrain = await client.GetServiceAsync(cancellationToken);
        int count = 0;
        await foreach (NetBrainDevice device in netbrain.Devices.EnumerateAsync(cancellationToken: cancellationToken))
        {
            if (device.Vendor == vendor) count++;
        }
        return count;
    }
}
#endregion

#region doubles
// Every client, service and area client has a protected constructor for a test double and virtual members to override.
internal sealed class FakeClient(NetBrainService service) : NetBrainClient
{
    public override Task<NetBrainService> GetServiceAsync(CancellationToken cancellationToken = default) => Task.FromResult(service);
}

internal sealed class FakeService(NetBrainDevicesClient devices) : NetBrainService
{
    public override NetBrainDevicesClient Devices => devices;
}

internal sealed class FakeDevices(params NetBrainDevice[] devices) : NetBrainDevicesClient
{
    public override async IAsyncEnumerable<NetBrainDevice> EnumerateAsync(NetBrainDeviceQuery? query = null, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        foreach (NetBrainDevice device in devices)
        {
            cancellationToken.ThrowIfCancellationRequested();
            await Task.Yield();
            yield return device;
        }
    }
}
#endregion

internal static class Testing
{
    internal static async Task<bool> CountsAsync()
    {
        #region test
        // Devices carry their attributes as NetBrain sent them; Vendor reads the "vendor" attribute.
        NetBrainDevice cisco = new() { Hostname = "core1", Attributes = Attributes("vendor", "Cisco") };
        NetBrainDevice juniper = new() { Hostname = "edge1", Attributes = Attributes("vendor", "Juniper") };
        await using NetBrainClient client = new FakeClient(new FakeService(new FakeDevices(cisco, juniper)));

        int count = await Inventory.CountVendorAsync(client, "Cisco");
        return count == 1; // Assert.Equal(1, count) in a test framework.
        #endregion
    }

    private static Dictionary<string, JsonElement> Attributes(string name, string value)
    {
        using JsonDocument text = JsonDocument.Parse("\"" + JsonEncodedText.Encode(value) + "\"");
        return new(StringComparer.OrdinalIgnoreCase) { [name] = text.RootElement.Clone() };
    }
}
