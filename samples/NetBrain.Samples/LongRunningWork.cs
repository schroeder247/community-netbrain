// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Net;
using Community.NetBrain.Discovery;
using Community.NetBrain.Paths;
using Community.NetBrain.Services;

namespace Community.NetBrain.Samples;

/// <summary>Lesson 4: work NetBrain runs as a task, and waiting for it.</summary>
internal static class LongRunningWork
{
    internal static async Task DiscoveryAsync(NetBrainService netbrain, CancellationToken cancellationToken)
    {
        #region discovery
        // Starts the run and follows it; answers what this run found, not an earlier one.
        IReadOnlyList<NetBrainDiscoveryResult> found = await netbrain.Discovery.RunAndWaitAsync(
            "Nightly core", new() { Interval = TimeSpan.FromSeconds(10), Timeout = TimeSpan.FromMinutes(30) }, cancellationToken);
        Console.WriteLine($"{found.Count} devices answered");
        #endregion
    }

    internal static async Task PathAsync(NetBrainR11Service netbrain, CancellationToken cancellationToken)
    {
        #region path
        IPAddress source = IPAddress.Parse("10.1.1.10");
        NetBrainPathGateway gateway = (await netbrain.Paths.ResolveGatewaysAsync(source.ToString(), cancellationToken))[0];
        NetBrainPathCalculation path = await netbrain.Paths.RunAndWaitAsync(
            new NetBrainPathRequest(source, gateway, IPAddress.Parse("10.2.2.20")) { DestinationPort = 443 },
            new() { Timeout = TimeSpan.FromMinutes(5) }, cancellationToken);
        Console.WriteLine(path.TaskId);
        #endregion
    }

    internal static async Task ResumeAsync(NetBrainR11Service netbrain, NetBrainPathRequest request, CancellationToken cancellationToken)
    {
        #region resume
        // Start now and keep the id: a later process, or a later run of this one, waits for the same calculation.
        string taskId = await netbrain.Paths.StartAsync(request, cancellationToken);
        NetBrainPathCalculation path = await netbrain.Paths.WaitAsync(taskId, cancellationToken: cancellationToken);
        Console.WriteLine(path.Overview.Count);
        #endregion
    }
}
