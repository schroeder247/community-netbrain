// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Collections.Concurrent;
using System.Net;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Community.NetBrain.Tests;

/// <summary>
/// A NetBrain server in the test's process: an <see cref="HttpMessageHandler"/> that answers by method and path (under
/// <c>/ServicesAPI/API</c>) and records every request. Answers are NetBrain-shaped JSON with a status code.
/// </summary>
internal sealed class FakeNetBrain : HttpMessageHandler
{
    public const string Token = "fake-token-1";
    private readonly ConcurrentDictionary<string, Func<Recorded, (HttpStatusCode, string)>> _routes = new(StringComparer.OrdinalIgnoreCase);
    private readonly ConcurrentDictionary<string, (byte[] Content, string MediaType, string? FileName)> _files = new(StringComparer.OrdinalIgnoreCase);
    private int _logins;

    public FakeNetBrain()
    {
        On("POST", "/V1/Session", _ => Ok("\"token\":\"" + NextToken() + "\""));
        On("DELETE", "/V1/Session", _ => Ok());
        On("PUT", "/V1/Session/CurrentDomain", _ => Ok());
        On("GET", "/V1/System/ProductVersion", _ => Ok("\"productVersion\":\"13.0\",\"softwareVersion\":\"13.0.1\""));
    }

    public ConcurrentQueue<Recorded> Requests { get; } = new();

    public int Logins => _logins;

    public static (HttpStatusCode, string) Ok(string fields = "") =>
        (HttpStatusCode.OK, "{" + fields + (fields.Length > 0 ? "," : string.Empty) + "\"statusCode\":790200,\"statusDescription\":\"Success.\"}");

    public static (HttpStatusCode, string) Refuse(int code, string description) =>
        (HttpStatusCode.OK, "{\"statusCode\":" + code + ",\"statusDescription\":\"" + description + "\"}");

    public FakeNetBrain On(string method, string path, Func<Recorded, (HttpStatusCode, string)> answer)
    {
        _routes[method + " " + path] = answer;
        return this;
    }

    /// <summary>Answers a call with a file of <paramref name="mediaType"/> rather than JSON.</summary>
    public FakeNetBrain OnFile(string method, string path, byte[] content, string mediaType, string? fileName = null)
    {
        _files[method + " " + path] = (content, mediaType, fileName);
        return this;
    }

    public NetBrainClientBuilder Builder(ILoggerFactory? logging = null)
    {
        NetBrainClientBuilder builder = NetBrainClient.CreateBuilder()
            .WithEndpoint("https://netbrain.test")
            .WithLogin("automation", "s3cret-pass")
            .WithMaxRetries(0)
            .ConfigureHttpClientBuilder(http => http.ConfigurePrimaryHttpMessageHandler(() => this));
        return logging is null ? builder : builder.UseLogging(logging);
    }

    public IReadOnlyList<Recorded> Calls(string method, string path) =>
        [.. Requests.Where(r => r.Method == method && string.Equals(r.Path, path, StringComparison.OrdinalIgnoreCase))];

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        string body = request.Content is null ? string.Empty : await request.Content.ReadAsStringAsync(cancellationToken);
        string path = request.RequestUri!.AbsolutePath;
        int api = path.IndexOf("/ServicesAPI/API", StringComparison.OrdinalIgnoreCase);
        if (api >= 0) path = path[(api + "/ServicesAPI/API".Length)..];
        Recorded recorded = new(request.Method.Method, Uri.UnescapeDataString(path), request.RequestUri.Query,
            request.Headers.TryGetValues("token", out IEnumerable<string>? token) ? token.Single() : null, body);
        Requests.Enqueue(recorded);
        if (recorded.Method == "POST" && recorded.Path == "/V1/Session") Interlocked.Increment(ref _logins);
        if (_files.TryGetValue(recorded.Method + " " + recorded.Path, out (byte[] Content, string MediaType, string? FileName) file))
        {
            ByteArrayContent content = new(file.Content);
            content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(file.MediaType);
            if (file.FileName is not null) content.Headers.ContentDisposition = new System.Net.Http.Headers.ContentDispositionHeaderValue("attachment") { FileName = file.FileName };
            return new HttpResponseMessage(HttpStatusCode.OK) { Content = content, RequestMessage = request };
        }
        (HttpStatusCode status, string json) = _routes.TryGetValue(recorded.Method + " " + recorded.Path, out var answer)
            ? answer(recorded)
            : (HttpStatusCode.NotFound, "{\"statusCode\":793404,\"statusDescription\":\"Not found\"}");
        return new HttpResponseMessage(status) { Content = new StringContent(json, Encoding.UTF8, "application/json"), RequestMessage = request };
    }

    private string NextToken() => "fake-token-" + (_logins).ToString(System.Globalization.CultureInfo.InvariantCulture);

    /// <summary>One request as the fake received it.</summary>
    internal sealed record Recorded(string Method, string Path, string Query, string? Token, string Body)
    {
        public IReadOnlyList<string> QueryValues(string name) =>
            [.. Query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries)
                .Select(p => p.Split('=', 2))
                .Where(p => string.Equals(Uri.UnescapeDataString(p[0]), name, StringComparison.Ordinal))
                .Select(p => p.Length > 1 ? Uri.UnescapeDataString(p[1]) : string.Empty)];
    }
}
