// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Collections.Concurrent;
using System.Management.Automation;
using System.Management.Automation.Runspaces;
using System.Net;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using SmaPowerShell = System.Management.Automation.PowerShell;

namespace Community.NetBrain.PowerShell.Tests;

/// <summary>Runs the module's cmdlets in a runspace against a <see cref="ModuleServer"/>.</summary>
internal static class ModuleHarness
{
    private static readonly string s_module = Path.Combine(Path.GetDirectoryName(typeof(NetBrainCmdlet).Assembly.Location)!, "Community.NetBrain.psd1");

    public static CancellationToken Ct => TestContext.Current.CancellationToken;

    public static NetBrainClient Client(ModuleServer server, NetBrainServiceVersion family) => NetBrainClient.CreateBuilder()
        .WithEndpoint("https://netbrain.test")
        .WithLogin("automation", "s3cret-pass")
        .WithMaxRetries(0)
        .WithServiceVersion(family)
        .ConfigureHttpClientBuilder(http => http.ConfigurePrimaryHttpMessageHandler(() => server))
        .Build();

    public static async Task<NetBrainConnection> ConnectAsync(NetBrainClient client) =>
        new("test", client, await client.GetServiceAsync(Ct), "automation", sessionPerCommand: false);

    /// <summary>
    /// A shell whose runspace can load the module anywhere. A runspace hosted outside pwsh starts under the Restricted
    /// execution policy on Windows, which refuses the module's format file; pwsh itself defaults to RemoteSigned. Elsewhere
    /// there are no execution policies, and setting one throws.
    /// </summary>
    public static SmaPowerShell Shell()
    {
        InitialSessionState state = InitialSessionState.CreateDefault();
        if (OperatingSystem.IsWindows()) state.ExecutionPolicy = Microsoft.PowerShell.ExecutionPolicy.Bypass;   // only Windows has execution policies
        return SmaPowerShell.Create(state);
    }

    public static SmaPowerShell Command(string name, NetBrainConnection connection)
    {
        SmaPowerShell shell = Shell();
        shell.AddCommand("Import-Module").AddParameter("Name", s_module).Invoke();
        shell.Commands.Clear();
        shell.AddCommand(name).AddParameter("Connection", connection);
        return shell;
    }

    public static async Task<PSObject[]> InvokeAsync(SmaPowerShell shell, params object[] input)
    {
        if (input.Length == 0)
        {
            using PSDataCollection<PSObject> output = await shell.InvokeAsync();
            return [.. output];
        }
        using PSDataCollection<object> pipeline = [.. input];
        pipeline.Complete();
        using PSDataCollection<PSObject> piped = await shell.InvokeAsync(pipeline);
        return [.. piped];
    }
}

/// <summary>
/// A NetBrain server for the module's tests: signs in, answers success with the fields a test gives a call, and
/// refuses a call as NetBrain refuses a name that names nothing when the test asks it to.
/// </summary>
internal sealed class ModuleServer : HttpMessageHandler
{
    private readonly ConcurrentDictionary<string, string> _answers = new(StringComparer.OrdinalIgnoreCase);
    private readonly ConcurrentDictionary<string, string> _replies = new(StringComparer.OrdinalIgnoreCase);
    private readonly ConcurrentDictionary<string, Func<ModuleCall, bool>> _refusals = new(StringComparer.OrdinalIgnoreCase);
    private readonly ConcurrentDictionary<string, byte> _notServed = new(StringComparer.OrdinalIgnoreCase);

    public ConcurrentQueue<ModuleCall> Requests { get; } = new();

    public void Answer(string method, string path, string fields) => _answers[method + " " + path] = fields;

    /// <summary>Answers a call with <paramref name="json"/> as it is, status code included.</summary>
    public void Reply(string method, string path, string json) => _replies[method + " " + path] = json;

    public void Refuse(string method, string path, Func<ModuleCall, bool> when) => _refusals[method + " " + path] = when;

    /// <summary>Answers a call with HTTP 404 and a web server's page, as a release without the endpoint does.</summary>
    public void NotServed(string method, string path) => _notServed[method + " " + path] = 0;

    public IReadOnlyList<ModuleCall> Calls(string method, string path) =>
        [.. Requests.Where(r => r.Method == method && string.Equals(r.Path, path, StringComparison.OrdinalIgnoreCase))];

    public string Body(string method, string path) => Calls(method, path).Single().Body;

    /// <summary>Answers the calls under <paramref name="prefix"/>, as "METHOD path", in the order they came.</summary>
    public string[] CallsUnder(string prefix) =>
        [.. Requests.Where(r => r.Path.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)).Select(r => r.Method + " " + r.Path)];

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        string body = request.Content is null ? string.Empty : await request.Content.ReadAsStringAsync(cancellationToken);
        string path = request.RequestUri!.AbsolutePath;
        path = Uri.UnescapeDataString(path[(path.IndexOf("/ServicesAPI/API", StringComparison.OrdinalIgnoreCase) + "/ServicesAPI/API".Length)..]);
        ModuleCall call = new(request.Method.Method, path, request.RequestUri.Query, body);
        string key = call.Method + " " + call.Path;
        if (key != "POST /V1/Session") Requests.Enqueue(call);
        if (_notServed.ContainsKey(key))
            return new HttpResponseMessage(HttpStatusCode.NotFound) { Content = new StringContent("<html>Not Found</html>", Encoding.UTF8, "text/html"), RequestMessage = request };
        string json = key == "POST /V1/Session"
            ? "{\"token\":\"t-1\",\"statusCode\":790200}"
            : _replies.TryGetValue(key, out string? whole) ? whole
            : _refusals.TryGetValue(key, out Func<ModuleCall, bool>? when) && when(call)
                ? "{\"statusCode\":791006,\"statusDescription\":\"site does not exist.\"}"
                : "{" + (_answers.TryGetValue(key, out string? fields) ? fields + "," : string.Empty) + "\"statusCode\":790200,\"statusDescription\":\"Success.\"}";
        return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(json, Encoding.UTF8, "application/json"), RequestMessage = request };
    }
}

/// <summary>A call the <see cref="ModuleServer"/> received.</summary>
internal sealed record ModuleCall(string Method, string Path, string Query, string Body);
