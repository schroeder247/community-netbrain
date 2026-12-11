// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Collections.Concurrent;
using System.Management.Automation;
using System.Net;
using System.Text;
using System.Text.Json;
using Community.NetBrain.Sites;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using SmaPowerShell = System.Management.Automation.PowerShell;

namespace Community.NetBrain.PowerShell.Tests;

public sealed class SiteCommandTests
{
    private const string Transactions = "/V1/CMDB/Sites/Transactions";
    private static readonly string s_module = Path.Combine(Path.GetDirectoryName(typeof(NetBrainCmdlet).Assembly.Location)!, "Community.NetBrain.psd1");

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static NetBrainClient Client(Server server, NetBrainServiceVersion family) => NetBrainClient.CreateBuilder()
        .WithEndpoint("https://netbrain.test")
        .WithLogin("automation", "s3cret-pass")
        .WithMaxRetries(0)
        .WithServiceVersion(family)
        .ConfigureHttpClientBuilder(http => http.ConfigurePrimaryHttpMessageHandler(() => server))
        .Build();

    private static async Task<NetBrainConnection> ConnectAsync(NetBrainClient client) =>
        new("test", client, await client.GetServiceAsync(Ct), "automation", sessionPerCommand: false);

    private static SmaPowerShell Command(string name, NetBrainConnection connection)
    {
        SmaPowerShell shell = SmaPowerShell.Create();
        shell.AddCommand("Import-Module").AddParameter("Name", s_module).Invoke();
        shell.Commands.Clear();
        shell.AddCommand(name).AddParameter("Connection", connection);
        return shell;
    }

    private static async Task InvokeAsync(SmaPowerShell shell, params object[] input)
    {
        if (input.Length == 0)
        {
            using PSDataCollection<PSObject> output = await shell.InvokeAsync();
            return;
        }
        using PSDataCollection<object> pipeline = [.. input];
        pipeline.Complete();
        using PSDataCollection<PSObject> piped = await shell.InvokeAsync(pipeline);
    }

    [Fact]
    public async Task Piped_hostnames_are_added_in_one_call_inside_one_committed_transaction()
    {
        using Server server = new();
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R13);
        NetBrainConnection connection = await ConnectAsync(client);
        using SmaPowerShell shell = Command("Add-NBSiteDevice", connection);
        shell.AddParameter("Path", "My Network/EMEA/Berlin");

        await InvokeAsync(shell, "ber-core1", "ber-core2");

        Assert.False(shell.HadErrors, string.Join("; ", shell.Streams.Error));
        Assert.Equal(["POST " + Transactions, "POST /V1/CMDB/Sites/Devices", "PUT " + Transactions, "DELETE " + Transactions], server.SiteCalls());
        JsonElement body = JsonElement.Parse(server.Body("POST", "/V1/CMDB/Sites/Devices"));
        Assert.Equal("My Network/EMEA/Berlin", body.GetProperty("sitePath").GetString());
        Assert.Equal(["ber-core1", "ber-core2"], body.GetProperty("devices").EnumerateArray().Select(d => d.GetString()));
        Assert.False(JsonElement.Parse(server.Body("PUT", Transactions)).GetProperty("rebuildSite").GetBoolean());
    }

    [Fact]
    public async Task Piped_sites_are_named_by_path_and_a_refusal_discards_the_whole_transaction()
    {
        using Server server = new();
        server.Refuse("DELETE", "/V1/CMDB/Sites", call => call.Query.Contains("Old2", StringComparison.Ordinal));
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.V8);
        NetBrainConnection connection = await ConnectAsync(client);
        using SmaPowerShell shell = Command("Remove-NBSite", connection);
        shell.AddParameter("Confirm", false);

        await InvokeAsync(shell, new NetBrainSite { Id = "id-1", Path = "My Network/Old1" }, new NetBrainSite { Id = "id-2", Path = "My Network/Old2" });

        ErrorRecord error = Assert.Single(shell.Streams.Error);
        Assert.StartsWith("NetBrainRefused.NotFound", error.FullyQualifiedErrorId, StringComparison.Ordinal);
        Assert.Equal(["POST " + Transactions, "DELETE /V1/CMDB/Sites", "DELETE /V1/CMDB/Sites", "DELETE " + Transactions], server.SiteCalls());
        Assert.All(server.Calls("DELETE", "/V1/CMDB/Sites"), call =>
        {
            Assert.Contains("sitePath=My%20Network%2FOld", call.Query, StringComparison.Ordinal);
            Assert.DoesNotContain("siteId", call.Query, StringComparison.Ordinal);
        });
    }

    [Fact]
    public async Task WhatIf_creates_nothing_and_opens_no_transaction()
    {
        using Server server = new();
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R13);
        NetBrainConnection connection = await ConnectAsync(client);
        using SmaPowerShell shell = Command("New-NBSite", connection);
        shell.AddParameter("Path", new[] { "My Network/EU", "My Network/EU/Paris" }).AddParameter("WhatIf");

        await InvokeAsync(shell);

        Assert.False(shell.HadErrors, string.Join("; ", shell.Streams.Error));
        Assert.Empty(server.Requests);
    }

    [Fact]
    public async Task Setting_one_property_writes_back_the_others_as_they_were_read()
    {
        using Server server = new();
        server.Answer("GET", "/V1/CMDB/Sites/SiteInfo", "\"siteInfo\":{\"siteId\":\"s-7\",\"sitePath\":\"My Network/EMEA/Berlin\",\"siteType\":2,"
            + "\"properties\":{\"name\":\"Berlin\",\"region\":\"EMEA\",\"locAdr\":\"Alexanderplatz 1\",\"employeeNum\":40,\"deviceNum\":8,\"customizedInfo\":{\"tags\":\"core\",\"owner\":\"noc\"}}}");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R12);
        NetBrainConnection connection = await ConnectAsync(client);
        using SmaPowerShell shell = Command("Set-NBSiteProperty", connection);
        shell.AddParameter("Path", "My Network/EMEA/Berlin")
            .AddParameter("Region", "Europe").AddParameter("CustomizedInfo", new System.Collections.Hashtable { ["owner"] = "neteng" });

        await InvokeAsync(shell);

        Assert.False(shell.HadErrors, string.Join("; ", shell.Streams.Error));
        Assert.Equal(["POST " + Transactions, "GET /V1/CMDB/Sites/SiteInfo", "PUT /V1/CMDB/Sites/SiteInfo", "PUT " + Transactions, "DELETE " + Transactions], server.SiteCalls());
        JsonElement properties = JsonElement.Parse(server.Body("PUT", "/V1/CMDB/Sites/SiteInfo")).GetProperty("properties");
        Assert.Equal(("Europe", "Alexanderplatz 1", 40), (properties.GetProperty("region").GetString(), properties.GetProperty("locAdr").GetString(), properties.GetProperty("employeeNum").GetInt32()));
        Assert.Equal(("core", "neteng"), (properties.GetProperty("customizedInfo").GetProperty("tags").GetString(), properties.GetProperty("customizedInfo").GetProperty("owner").GetString()));
        Assert.False(properties.TryGetProperty("name", out _));
    }

    [Fact]
    public async Task A_site_property_change_on_8x_is_one_version_error_and_nothing_is_sent()
    {
        using Server server = new();
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.V8);
        NetBrainConnection connection = await ConnectAsync(client);
        using SmaPowerShell shell = Command("Set-NBSiteProperty", connection);
        shell.AddParameter("Path", "My Network/EMEA/Berlin").AddParameter("Region", "Europe");

        await InvokeAsync(shell);

        Assert.Equal("NetBrainVersion,Community.NetBrain.PowerShell.Commands.SetNBSitePropertyCommand", Assert.Single(shell.Streams.Error).FullyQualifiedErrorId);
        Assert.Empty(server.Requests);
    }

    [Fact]
    public void Deleting_a_site_asks_for_confirmation_at_high_impact()
    {
        CmdletAttribute remove = (CmdletAttribute)Attribute.GetCustomAttribute(typeof(Commands.RemoveNBSiteCommand), typeof(CmdletAttribute))!;

        Assert.Equal(ConfirmImpact.High, remove.ConfirmImpact);
    }

    /// <summary>A NetBrain server in the test's process: answers success unless told otherwise, and records every request.</summary>
    private sealed class Server : HttpMessageHandler
    {
        private readonly ConcurrentDictionary<string, string> _answers = new(StringComparer.OrdinalIgnoreCase);
        private readonly ConcurrentDictionary<string, Func<Call, bool>> _refusals = new(StringComparer.OrdinalIgnoreCase);

        public ConcurrentQueue<Call> Requests { get; } = new();

        public void Answer(string method, string path, string fields) => _answers[method + " " + path] = fields;

        public void Refuse(string method, string path, Func<Call, bool> when) => _refusals[method + " " + path] = when;

        public IReadOnlyList<Call> Calls(string method, string path) =>
            [.. Requests.Where(r => r.Method == method && string.Equals(r.Path, path, StringComparison.OrdinalIgnoreCase))];

        public string Body(string method, string path) => Calls(method, path).Single().Body;

        public string[] SiteCalls() =>
            [.. Requests.Where(r => r.Path.StartsWith("/V1/CMDB/Sites", StringComparison.OrdinalIgnoreCase)).Select(r => r.Method + " " + r.Path)];

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            string body = request.Content is null ? string.Empty : await request.Content.ReadAsStringAsync(cancellationToken);
            string path = request.RequestUri!.AbsolutePath;
            path = Uri.UnescapeDataString(path[(path.IndexOf("/ServicesAPI/API", StringComparison.OrdinalIgnoreCase) + "/ServicesAPI/API".Length)..]);
            Call call = new(request.Method.Method, path, request.RequestUri.Query, body);
            string key = call.Method + " " + call.Path;
            if (key != "POST /V1/Session") Requests.Enqueue(call);
            string json = key == "POST /V1/Session"
                ? "{\"token\":\"t-1\",\"statusCode\":790200}"
                : _refusals.TryGetValue(key, out Func<Call, bool>? when) && when(call)
                    ? "{\"statusCode\":791006,\"statusDescription\":\"site does not exist.\"}"
                    : "{" + (_answers.TryGetValue(key, out string? fields) ? fields + "," : string.Empty) + "\"statusCode\":790200,\"statusDescription\":\"Success.\"}";
            return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(json, Encoding.UTF8, "application/json"), RequestMessage = request };
        }
    }

    private sealed record Call(string Method, string Path, string Query, string Body);
}
