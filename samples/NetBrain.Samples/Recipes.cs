// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Devices;
using Community.NetBrain.Events;
using Community.NetBrain.Services;

namespace Community.NetBrain.Samples;

/// <summary>The wiki's .NET recipes (wiki/Recipes-dotnet.md): short answers to common jobs, compiled.</summary>
internal static class Recipes
{
    internal static async Task ExportConfigurationsAsync(NetBrainService netbrain, CancellationToken cancellationToken)
    {
        #region export-configurations
        Directory.CreateDirectory("configs");
        await foreach (NetBrainDevice device in netbrain.Devices.EnumerateAsync(d => d.Site == "My Network/US/HQ", cancellationToken))
        {
            NetBrainDeviceConfiguration config = await netbrain.Devices.GetConfigurationAsync(device.Hostname, cancellationToken);
            await File.WriteAllTextAsync(Path.Combine("configs", device.Hostname + ".cfg"), config.Configuration, cancellationToken);
        }
        #endregion
    }

    internal static async Task CountByVendorAsync(NetBrainService netbrain, CancellationToken cancellationToken)
    {
        #region count-by-vendor
        Dictionary<string, int> byVendor = new(StringComparer.OrdinalIgnoreCase);
        await foreach (NetBrainDevice device in netbrain.Devices.EnumerateAsync(cancellationToken: cancellationToken))
        {
            string vendor = device.Vendor ?? "(unknown)";
            byVendor[vendor] = byVendor.GetValueOrDefault(vendor) + 1;
        }

        foreach ((string vendor, int count) in byVendor.OrderByDescending(v => v.Value))
            Console.WriteLine($"{vendor,-20} {count,6}");
        #endregion
    }

    internal static async Task SetContactAsync(NetBrainService netbrain, CancellationToken cancellationToken)
    {
        #region set-attribute
        NetBrainDeviceQuery query = new NetBrainDeviceQuery().WithAttribute("model", "ISR4451");
        await foreach (NetBrainDevice device in netbrain.Devices.EnumerateAsync(query, cancellationToken))
            await netbrain.Devices.SetAttributeAsync(device.Hostname, "contact", "NOC, +1 555 0100", cancellationToken);
        #endregion
    }

    internal static async Task StaleDevicesAsync(NetBrainService netbrain, CancellationToken cancellationToken)
    {
        #region stale-devices
        // LastDiscovered is filtered here, after NetBrain's filter on vendor: NetBrain cannot filter by date.
        DateTimeOffset cutoff = DateTimeOffset.UtcNow.AddDays(-30);
        await foreach (NetBrainDevice device in netbrain.Devices.EnumerateAsync(d => d.Vendor == "Cisco", cancellationToken))
        {
            if (device.LastDiscovered is { } seen && seen < cutoff)
                Console.WriteLine($"{device.Hostname} last discovered {seen:d}");
        }
        #endregion
    }

    internal static async Task AcknowledgeErrorsAsync(NetBrainService netbrain, CancellationToken cancellationToken)
    {
        #region acknowledge-errors
        NetBrainEventQuery today = new() { Levels = [NetBrainEventLevel.Error], Start = DateTimeOffset.UtcNow.Date };
        IReadOnlyList<NetBrainEvent> errors = await netbrain.EventConsole.ListAsync(today, cancellationToken);
        if (errors.Count > 0)
            await netbrain.EventConsole.UpdateAsync(errors.Select(e => e.EventId), NetBrainEventChange.Acknowledge, cancellationToken);
        #endregion
    }

    internal static async Task TimeLimitAsync(NetBrainService netbrain)
    {
        #region time-limit
        // Stop reading, and stop paging, after two minutes, whatever is left.
        using CancellationTokenSource limit = new(TimeSpan.FromMinutes(2));
        try
        {
            await foreach (NetBrainDevice device in netbrain.Devices.EnumerateAsync(cancellationToken: limit.Token))
                Console.WriteLine(device.Hostname);
        }
        catch (OperationCanceledException) when (limit.IsCancellationRequested)
        {
            Console.WriteLine("Stopped after two minutes.");
        }
        #endregion
    }
}
