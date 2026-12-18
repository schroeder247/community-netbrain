// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Globalization;
using System.Text;
using Community.NetBrain.Devices;
using Community.NetBrain.Services;

namespace Community.NetBrain.Samples;

/// <summary>The wiki's .NET tutorial (wiki/Tutorial-Inventory-Report-dotnet.md): a device inventory report, built step by step.</summary>
internal static class InventoryReport
{
    #region row
    /// <summary>One line of the report.</summary>
    internal sealed record InventoryRow(string Hostname, string? ManagementIp, string? Vendor, string? Model, string? Site, DateTimeOffset? LastDiscovered)
    {
        public bool IsStale(DateTimeOffset cutoff) => LastDiscovered is null || LastDiscovered < cutoff;
    }
    #endregion

    #region connect
    internal static NetBrainClient CreateClient()
    {
        // Everything that differs between servers comes from the environment, so the same build runs anywhere.
        static string Setting(string name) =>
            Environment.GetEnvironmentVariable(name) ?? throw new InvalidOperationException($"Set {name} first.");

        return NetBrainClient.CreateBuilder()
            .WithEndpoint(Setting("NETBRAIN_ENDPOINT"))
            .WithLogin(Setting("NETBRAIN_USER"), Setting("NETBRAIN_PASSWORD"))
            .WithDomain(Setting("NETBRAIN_TENANT"), Setting("NETBRAIN_DOMAIN"))
            .Build();
    }
    #endregion

    #region collect
    internal static async Task<IReadOnlyList<InventoryRow>> CollectAsync(NetBrainService netbrain, string site, CancellationToken cancellationToken)
    {
        List<InventoryRow> rows = [];
        // NetBrain filters by site; the loop reads one page at a time.
        await foreach (NetBrainDevice device in netbrain.Devices.EnumerateAsync(d => d.Site == site, cancellationToken))
            rows.Add(new InventoryRow(device.Hostname, device.ManagementIp, device.Vendor, device.Model, device.Site, device.LastDiscovered));
        return rows;
    }
    #endregion

    #region write
    internal static async Task WriteCsvAsync(IReadOnlyList<InventoryRow> rows, string path, DateTimeOffset cutoff, CancellationToken cancellationToken)
    {
        StringBuilder csv = new("Hostname,ManagementIp,Vendor,Model,Site,LastDiscovered,Stale\n");
        foreach (InventoryRow row in rows.OrderBy(r => r.Hostname, StringComparer.OrdinalIgnoreCase))
        {
            string[] fields = [row.Hostname, row.ManagementIp ?? "", row.Vendor ?? "", row.Model ?? "", row.Site ?? "",
                row.LastDiscovered?.ToString("u", CultureInfo.InvariantCulture) ?? "", row.IsStale(cutoff) ? "yes" : "no"];
            csv.AppendLine(string.Join(',', fields.Select(Quote)));
        }
        await File.WriteAllTextAsync(path, csv.ToString(), cancellationToken);

        static string Quote(string value) =>
            value.Contains(',', StringComparison.Ordinal) || value.Contains('"', StringComparison.Ordinal)
                ? '"' + value.Replace("\"", "\"\"", StringComparison.Ordinal) + '"'
                : value;
    }
    #endregion

    internal static async Task<int> MainAsync(string[] args)
    {
        #region main
        string site = args.Length > 0 ? args[0] : "My Network";
        using CancellationTokenSource stop = new();
        Console.CancelKeyPress += (_, e) => { e.Cancel = true; stop.Cancel(); };   // Ctrl+C stops paging cleanly

        try
        {
            await using NetBrainClient client = CreateClient();
            NetBrainService netbrain = await client.GetServiceAsync(stop.Token);

            IReadOnlyList<InventoryRow> rows = await CollectAsync(netbrain, site, stop.Token);
            await WriteCsvAsync(rows, "inventory.csv", DateTimeOffset.UtcNow.AddDays(-30), stop.Token);
            Console.WriteLine($"{rows.Count} devices written to inventory.csv");
            return 0;
        }
        catch (NetBrainApiException refusal)
        {
            await Console.Error.WriteLineAsync($"NetBrain refused {refusal.Method} {refusal.Path}: {refusal.Kind} ({refusal.StatusDescription})");
            return 1;
        }
        catch (OperationCanceledException) when (stop.IsCancellationRequested)
        {
            await Console.Error.WriteLineAsync("Cancelled.");
            return 2;
        }
        #endregion
    }
}
