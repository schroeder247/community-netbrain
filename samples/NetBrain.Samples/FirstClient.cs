// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Services;

namespace Community.NetBrain.Samples;

/// <summary>Lesson 1: a client, its service, and the release family.</summary>
internal static class FirstClient
{
    internal static async Task ConnectAsync(string userName, string password)
    {
        #region connect
        await using NetBrainClient client = NetBrainClient.CreateBuilder()
            .WithEndpoint("netbrain.example.com")
            .WithLogin(userName, password)
            .WithDomain("Initial Tenant", "Production")
            .Build();

        // Signs in on first use, asks the server for its release and answers that family's service.
        NetBrainService netbrain = await client.GetServiceAsync();
        NetBrainProductVersion version = await netbrain.GetProductVersionAsync();
        Console.WriteLine($"{version.ProductVersion} ({version.ServiceVersion})");
        #endregion
    }

    internal static async Task FamilyAsync(NetBrainClient client)
    {
        #region family
        // R12 and later only: the type says so, and an older server is a NetBrainVersionException here.
        NetBrainR12Service r12 = await client.GetServiceAsync<NetBrainR12Service>();

        // Or branch on what the server is.
        NetBrainService netbrain = await client.GetServiceAsync();
        if (netbrain is NetBrainR12Service modern)
        {
            Console.WriteLine($"Neighbors are typed: {modern.Topology}");
        }
        #endregion
        _ = r12;
    }

    internal static NetBrainClient Pinned(string clientId, string secret)
    {
        #region pinned
        // OAuth client credentials (R12 and later) leave no session behind; pinning the family skips one call.
        return NetBrainClient.CreateBuilder()
            .WithEndpoint("https://netbrain.example.com:8443")
            .WithClientSecret(clientId, secret)
            .WithServiceVersion(NetBrainServiceVersion.R13)
            .WithDomain("Initial Tenant", "Production")
            .Build();
        #endregion
    }
}
