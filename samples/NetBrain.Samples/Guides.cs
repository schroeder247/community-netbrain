// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Catalog;
using Community.NetBrain.Services;
using Community.NetBrain.Sites;
using Community.NetBrain.Topology;

namespace Community.NetBrain.Samples;

/// <summary>The how-to guides' code.</summary>
internal static class Guides
{
    internal static async Task TransactionAsync(NetBrainService netbrain, CancellationToken cancellationToken)
    {
        #region transaction
        // One transaction per session: begin it, make every change, then commit. The SDK sends its heartbeat while it
        // is open, and disposing it rolls back whatever was not committed, even when an exception left the block.
        await using NetBrainSiteTransaction transaction = await netbrain.Sites.BeginTransactionAsync(cancellationToken);
        await netbrain.Sites["My Network/EU"].CreateContainerAsync(cancellationToken);
        NetBrainSiteClient london = netbrain.Sites["My Network/EU/London"];
        await london.CreateLeafAsync(cancellationToken);
        await london.AddDevicesAsync(["lon-core1", "lon-core2"], cancellationToken);
        await transaction.CommitAsync(rebuildSite: true, cancellationToken);
        #endregion
    }

    internal static async Task BranchAsync(NetBrainClient client, CancellationToken cancellationToken)
    {
        #region branch
        NetBrainService netbrain = await client.GetServiceAsync(cancellationToken);
        switch (netbrain)
        {
            case NetBrainR12Service r12:
                // R12 and later answer neighbors by topology.
                IReadOnlyList<NetBrainNeighbor> neighbors = await r12.Topology.GetNeighborsAsync(["core1"], cancellationToken: cancellationToken);
                Console.WriteLine($"{neighbors.Count} neighbors");
                break;
            case NetBrainV8Service:
                Console.WriteLine($"{netbrain.Version}: the 8.x family has no neighbor call; read the topology another way.");
                break;
            default:
                Console.WriteLine($"{netbrain.Version}: not handled yet.");
                break;
        }
        #endregion
    }

    internal static void Catalog()
    {
        #region catalog
        // The catalog is built from NetBrain's documentation of every release: which family documents which call.
        NetBrainEndpoint? neighbors = NetBrainClient.Catalog.Find(HttpMethod.Get, "/V1/CMDB/Topology/Devices/Neighbors");
        foreach (NetBrainServiceVersion family in Enum.GetValues<NetBrainServiceVersion>())
        {
            Console.WriteLine($"{family}: {(neighbors?.IsAvailableIn(family) == true ? "documented" : "not documented")}");
        }

        // The catalog is the list of those endpoints; For narrows it to what one family documents.
        NetBrainEndpointCatalog r13 = NetBrainClient.Catalog.For(NetBrainServiceVersion.R13);
        Console.WriteLine($"R13 documents {r13.Count} of {NetBrainClient.Catalog.Count} endpoints, from {r13[0].Method} {r13[0].Path}.");
        #endregion
    }
}
