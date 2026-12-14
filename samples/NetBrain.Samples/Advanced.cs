// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Diagnostics;
using System.Net;
using Community.NetBrain.Catalog;
using Community.NetBrain.Devices;
using Community.NetBrain.Services;
using Community.NetBrain.Topology;
using Microsoft.Extensions.DependencyInjection;

namespace Community.NetBrain.Samples;

/// <summary>The advanced pages' code: builders, LINQ, release families and the HTTP pipeline.</summary>
internal static class Advanced
{
    internal static NetBrainClient Builder(string userName, string password)
    {
        #region builder
        // Every With* call returns the same builder; nothing is sent until the first call on the built client.
        return NetBrainClient.CreateBuilder()
            .WithEndpoint("https://netbrain.example.com")
            .WithLogin(userName, password)
            .WithDomain("Initial Tenant", "Production")
            .WithServiceVersion(NetBrainServiceVersion.R12)   // skip the release question
            .WithApplicationName("inventory-sync/2.1")         // added to the User-Agent NetBrain logs
            .WithTimeout(TimeSpan.FromSeconds(30))             // per attempt
            .WithMaxRetries(5)                                 // reads only: a write is never retried
            .Build();
        #endregion
    }

    internal static NetBrainClient Proxy(string clientId, string secret)
    {
        #region proxy
        return NetBrainClient.CreateBuilder()
            .WithEndpoint("netbrain.example.com")
            .WithClientSecret(clientId, secret)
            .ConfigureHttpClientBuilder(http => http
                // Change the SDK's own handler rather than replace it, so its connection pooling stays.
                .ConfigurePrimaryHttpMessageHandler((handler, _) =>
                    ((SocketsHttpHandler)handler).Proxy = new WebProxy("http://proxy.example.com:3128"))
                // A handler of your own runs on every attempt, inside the SDK's retries and timeout.
                .AddHttpMessageHandler(() => new CorrelationHandler()))
            .Build();
        #endregion
    }

    #region handler
    /// <summary>Stamps each request with a correlation id for the proxy's logs.</summary>
    internal sealed class CorrelationHandler : DelegatingHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            _ = request.Headers.TryAddWithoutValidation("X-Correlation-Id", Activity.Current?.TraceId.ToString() ?? Guid.NewGuid().ToString("N"));
            return base.SendAsync(request, cancellationToken);
        }
    }
    #endregion

    internal static async Task QueriesAsync(NetBrainService netbrain, CancellationToken cancellationToken)
    {
        #region queries
        // A query is an immutable record: each With* answers a new query, so a base query can be shared and refined.
        NetBrainDeviceQuery cisco = new NetBrainDeviceQuery()
            .WithAttribute("vendor", "Cisco")
            .IgnoringCase()
            .WithPageSize(50);

        NetBrainDeviceQuery hqCisco = cisco.Where(d => d.Site == "My Network/US/HQ");
        NetBrainDeviceQuery cores = cisco.WithHostname("core1", "core2");

        await foreach (NetBrainDevice device in netbrain.Devices.EnumerateAsync(hqCisco, cancellationToken))
        {
            Console.WriteLine(device.Hostname);
        }
        Console.WriteLine($"{cores.Hostnames.Count} hostnames, {cisco.Hostnames.Count} on the base query");
        #endregion
    }

    internal static async Task ServerSideAsync(NetBrainService netbrain, CancellationToken cancellationToken)
    {
        #region server-side
        string vendor = "Juniper";
        string[] edges = ["edge1", "edge2", "edge3"];

        // Captured variables are read, not compiled; == joined by && and list.Contains become NetBrain's own filter.
        IAsyncEnumerable<NetBrainDevice> devices = netbrain.Devices.EnumerateAsync(
            d => d.Vendor == vendor && edges.Contains(d.Hostname) && d.GetAttribute("mgmtVrf") == "OOB",
            cancellationToken);
        await foreach (NetBrainDevice device in devices)
        {
            Console.WriteLine($"{device.Hostname} {device.ManagementIp}");
        }
        #endregion
    }

    internal static async Task ClientSideAsync(NetBrainService netbrain, CancellationToken cancellationToken)
    {
        #region client-side
        // Narrow on the server first, then use .NET's LINQ for IAsyncEnumerable<T> for what NetBrain cannot filter.
        List<NetBrainDevice> oldIos = await netbrain.Devices
            .EnumerateAsync(d => d.Vendor == "Cisco", cancellationToken)
            .Where(d => d.SoftwareVersion?.StartsWith("15.", StringComparison.Ordinal) == true)
            .Take(20)                                   // stops the paging after twenty matches
            .ToListAsync(cancellationToken);

        Dictionary<string, int> bySite = await netbrain.Devices
            .EnumerateAsync(d => d.Vendor == "Cisco", cancellationToken)
            .CountBy(d => d.Site ?? "(none)")
            .ToDictionaryAsync(cancellationToken: cancellationToken);

        Console.WriteLine($"{oldIos.Count} on 15.x; {bySite.Count} sites");
        #endregion
    }

    internal static void Refused(NetBrainService netbrain)
    {
        #region refused
        try
        {
            // Not equality: NetBrain cannot filter by it, and the SDK will not fetch every device to filter here.
            _ = netbrain.Devices.EnumerateAsync(d => d.Hostname.StartsWith("core", StringComparison.Ordinal));
        }
        catch (NotSupportedException refused)
        {
            // The message names what can be sent: == on the named fields, &&, and list.Contains.
            Console.WriteLine(refused.Message);
        }
        #endregion
    }

    #region lowest-family
    /// <summary>Needs R12's topology: the parameter type says so, and the compiler holds every caller to it.</summary>
    internal static async Task<int> CountNeighborsAsync(NetBrainR12Service netbrain, string hostname, CancellationToken cancellationToken)
    {
        IReadOnlyList<NetBrainNeighbor> neighbors = await netbrain.Topology.GetNeighborsAsync([hostname], cancellationToken: cancellationToken);
        return neighbors.Count;
    }

    /// <summary>Works on every release: it uses only the shared core.</summary>
    internal static async Task<string> DescribeAsync(NetBrainService netbrain, CancellationToken cancellationToken)
    {
        NetBrainProductVersion version = await netbrain.GetProductVersionAsync(cancellationToken);
        return $"{version.ProductVersion} ({netbrain.Version})";
    }
    #endregion

    internal static async Task FamiliesAsync(NetBrainClient client, CancellationToken cancellationToken)
    {
        #region families
        NetBrainService netbrain = await client.GetServiceAsync(cancellationToken);
        Console.WriteLine(await DescribeAsync(netbrain, cancellationToken));

        // Each family's service overrides an area with its own client type: no cast, and the R12-only calls appear.
        if (netbrain is NetBrainR12Service r12)
        {
            NetBrainR12DevicesClient devices = r12.Devices;
            Console.WriteLine($"{devices.GetType().Name}; core1 has {await CountNeighborsAsync(r12, "core1", cancellationToken)} neighbors");
        }

        // Or ask for the family by type: an older server is a NetBrainVersionException, before anything else is sent.
        NetBrainR12Service required = await client.GetServiceAsync<NetBrainR12Service>(cancellationToken);
        _ = required;
        #endregion
    }

    internal static void CatalogQueries()
    {
        #region catalog
        // What R13 documents that R12 does not, by area: the catalog is data, so LINQ to Objects answers it.
        IEnumerable<IGrouping<string, NetBrainEndpoint>> added = NetBrainClient.Catalog.For(NetBrainServiceVersion.R13)
            .Where(e => !e.IsAvailableIn(NetBrainServiceVersion.R12))
            .GroupBy(e => e.Area)
            .OrderBy(g => g.Key, StringComparer.Ordinal);
        foreach (IGrouping<string, NetBrainEndpoint> area in added)
        {
            Console.WriteLine($"{area.Key}: {string.Join(", ", area.Select(e => e.Name))}");
        }
        #endregion
    }

    internal static async Task ConcurrentAsync(NetBrainClient client, IReadOnlyList<string> hostnames)
    {
        #region concurrent
        // One client per server, shared: concurrent calls share one session, and a sign-in is made once however many wait.
        using CancellationTokenSource deadline = new(TimeSpan.FromMinutes(2));
        NetBrainService netbrain = await client.GetServiceAsync(deadline.Token);

        await Parallel.ForEachAsync(hostnames, new ParallelOptions { MaxDegreeOfParallelism = 4, CancellationToken = deadline.Token },
            async (hostname, cancellationToken) =>
            {
                NetBrainDevice? device = await netbrain.Devices.GetAsync(hostname, cancellationToken);
                Console.WriteLine($"{hostname}: {device?.SoftwareVersion ?? "not found"}");
            });
        #endregion
    }

    internal static ActivityListener Tracing()
    {
        #region tracing
        // One span per NetBrain call, named by its endpoint template, with HTTP and NetBrain status codes as tags.
        // With OpenTelemetry: .AddSource("Community.NetBrain.*") on the tracer provider instead of a listener.
        ActivityListener listener = new()
        {
            ShouldListenTo = source => source.Name.StartsWith("Community.NetBrain", StringComparison.Ordinal),
            Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllDataAndRecorded,
            ActivityStopped = activity => Console.WriteLine(
                $"{activity.DisplayName} {activity.Duration.TotalMilliseconds:F0} ms netbrain.status_code={activity.GetTagItem("netbrain.status_code")}"),
        };
        ActivitySource.AddActivityListener(listener);
        return listener;
        #endregion
    }

    internal static ServiceProvider Keyed(string clientId, string secret)
    {
        #region keyed
        ServiceCollection services = new();
        services.AddLogging();
        services.AddNetBrainClient("prod", netbrain => netbrain.WithEndpoint("netbrain.example.com").WithClientSecret(clientId, secret));
        services.AddNetBrainClient("lab", netbrain => netbrain.WithEndpoint("nb-lab.example.com").WithClientSecret(clientId, secret));
        ServiceProvider provider = services.BuildServiceProvider();

        // In a constructor: ([FromKeyedServices("lab")] NetBrainClient lab).
        NetBrainClient lab = provider.GetRequiredKeyedService<NetBrainClient>("lab");
        Console.WriteLine(lab.Endpoint);
        return provider;
        #endregion
    }
}
