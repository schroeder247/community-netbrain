// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Nodes;
using Community.NetBrain.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Community.NetBrain.Samples;

/// <summary>Lesson 5: a client in an application: dependency injection, logging and the endpoints without a method.</summary>
internal static class Production
{
    internal static ServiceProvider Container(string clientId, string secret)
    {
        #region di
        ServiceCollection services = new();
        services.AddLogging();
        // One client for the application, built on first use with the container's logging, HTTP factory and metrics.
        services.AddNetBrainClient()
            .WithEndpoint("netbrain.example.com")
            .WithClientSecret(clientId, secret)
            .WithDomain("Initial Tenant", "Production");
        // A second server, resolved as a keyed service: [FromKeyedServices("lab")] NetBrainClient lab.
        services.AddNetBrainClient("lab")
            .WithEndpoint("nb-lab.example.com")
            .WithClientSecret(clientId, secret);
        // Reports whether each server signs in and answers.
        services.AddHealthChecks().AddNetBrain().AddNetBrain("lab");
        return services.BuildServiceProvider();
        #endregion
    }

    internal static void Configured(IServiceCollection services, IConfiguration configuration)
    {
        #region configuration
        // appsettings.json: "NetBrain": { "Endpoint": "netbrain.example.com", "ClientId": "...", "Tenant": "Initial Tenant" }
        // with the secret from user secrets or a vault as NetBrain:ClientSecret. Verbs after Bind override what it read.
        services.AddNetBrainClient()
            .Bind(configuration.GetSection("NetBrain"))
            .WithApplicationName("Inventory");
        #endregion
    }

    internal static NetBrainClient Logged(ILoggerFactory loggerFactory, string userName, string password)
    {
        #region logging
        // Information: sign-ins and refusals; Debug: every call by endpoint. Never a token, password or body.
        return NetBrainClient.CreateBuilder()
            .WithEndpoint("netbrain.example.com")
            .WithLogin(userName, password)
            .UseLogging(loggerFactory)
            .WithTimeout(TimeSpan.FromSeconds(60))
            .WithMaxRetries(2)
            .Build();
        #endregion
    }

    internal static async Task UntypedAsync(NetBrainService netbrain)
    {
        #region untyped
        // Checked against the endpoint catalog for the server's family first; NetBrain's status code on the reply.
        JsonElement reply = await netbrain.SendAsync(HttpMethod.Put, "/V1/CMDB/Devices/Attributes",
            body: new JsonObject { ["hostname"] = "core1", ["attributeName"] = "contact", ["attributeValue"] = "NOC" });
        Console.WriteLine(reply.GetProperty("statusDescription").GetString());
        #endregion
    }
}
