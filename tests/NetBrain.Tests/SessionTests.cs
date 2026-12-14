// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Net;
using Community.NetBrain.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;
using Xunit;

namespace Community.NetBrain.Tests;

public sealed class SessionTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Concurrent_first_calls_sign_in_once_and_send_the_token_header()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Tenants", _ => FakeNetBrain.Ok("\"tenants\":[]"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainService service = await client.GetServiceAsync(Ct);

        await Task.WhenAll(Enumerable.Range(0, 20).Select(_ => service.Tenants.GetAllAsync(Ct)));

        Assert.Equal(1, fake.Logins);
        Assert.All(fake.Calls("GET", "/V1/CMDB/Tenants"), r => Assert.Equal("fake-token-1", r.Token));
    }

    [Fact]
    public async Task The_working_domain_is_set_by_name_before_the_first_call_uses_the_token()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Tenants", _ => FakeNetBrain.Ok("\"tenants\":[{\"tenantId\":\"t1\",\"tenantName\":\"Initial Tenant\"}]"));
        fake.On("GET", "/V1/CMDB/Domains", r => FakeNetBrain.Ok(r.QueryValues("tenantId").Single() == "t1"
            ? "\"domains\":[{\"domainId\":\"d1\",\"domainName\":\"Production\",\"tenantId\":\"t1\"}]" : "\"domains\":[]"));
        fake.On("GET", "/V1/CMDB/DeviceGroups", _ => FakeNetBrain.Ok("\"deviceGroups\":[]"));
        await using NetBrainClient client = fake.Builder().WithDomain("initial tenant", "PRODUCTION").WithServiceVersion(NetBrainServiceVersion.R12).Build();

        await (await client.GetServiceAsync(Ct)).DeviceGroups.GetAllAsync(Ct);

        string[] order = [.. fake.Requests.Select(r => r.Method + " " + r.Path)];
        Assert.Equal(["POST /V1/Session", "GET /V1/CMDB/Tenants", "GET /V1/CMDB/Domains", "PUT /V1/Session/CurrentDomain", "GET /V1/CMDB/DeviceGroups"], order);
        Assert.Contains("\"tenantId\":\"t1\"", fake.Calls("PUT", "/V1/Session/CurrentDomain").Single().Body, StringComparison.Ordinal);
        Assert.Contains("\"domainId\":\"d1\"", fake.Calls("PUT", "/V1/Session/CurrentDomain").Single().Body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_working_domain_set_later_by_name_is_looked_up_and_by_id_is_not()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Tenants", _ => FakeNetBrain.Ok("\"tenants\":[{\"tenantId\":\"t1\",\"tenantName\":\"Initial Tenant\"}]"));
        fake.On("GET", "/V1/CMDB/Domains", _ => FakeNetBrain.Ok("\"domains\":[{\"domainId\":\"d1\",\"domainName\":\"Production\",\"tenantId\":\"t1\"}]"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R12).Build();

        await client.SetWorkingDomainAsync("initial tenant", "production", Ct);
        int lookups = fake.Calls("GET", "/V1/CMDB/Tenants").Count + fake.Calls("GET", "/V1/CMDB/Domains").Count;
        await client.SetWorkingDomainIdAsync("t2", "d2", Ct);

        string[] bodies = [.. fake.Calls("PUT", "/V1/Session/CurrentDomain").Select(c => c.Body)];
        Assert.Equal(2, lookups);
        Assert.Equal(lookups, fake.Calls("GET", "/V1/CMDB/Tenants").Count + fake.Calls("GET", "/V1/CMDB/Domains").Count);
        Assert.Equal("{\"tenantId\":\"t1\",\"domainId\":\"d1\"}", bodies[^2]);
        Assert.Equal("{\"tenantId\":\"t2\",\"domainId\":\"d2\"}", bodies[^1]);
        await Assert.ThrowsAsync<NetBrainNotFoundException>(() => client.SetWorkingDomainAsync("Edge", null, Ct));
        await Assert.ThrowsAsync<ArgumentException>(() => client.SetWorkingDomainAsync("Initial Tenant", " ", Ct));
    }

    [Fact]
    public async Task An_ended_session_is_signed_in_again_once_and_the_call_is_sent_again()
    {
        using FakeNetBrain fake = new();
        int calls = 0;
        fake.On("GET", "/V1/CMDB/Tenants", _ => Interlocked.Increment(ref calls) == 1
            ? FakeNetBrain.Refuse(795005, "Invalid token.")
            : FakeNetBrain.Ok("\"tenants\":[{\"tenantId\":\"t1\",\"tenantName\":\"A\"}]"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R11).Build();

        var tenants = await (await client.GetServiceAsync(Ct)).Tenants.GetAllAsync(Ct);

        Assert.Single(tenants);
        Assert.Equal(2, fake.Logins);
        Assert.Equal(["fake-token-1", "fake-token-2"], fake.Calls("GET", "/V1/CMDB/Tenants").Select(r => r.Token));
    }

    [Fact]
    public async Task DisposeAsync_signs_out_so_no_session_is_left_on_the_server()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Tenants", _ => FakeNetBrain.Ok("\"tenants\":[]"));
        NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        await (await client.GetServiceAsync(Ct)).Tenants.GetAllAsync(Ct);

        await client.DisposeAsync();

        Assert.Equal("fake-token-1", fake.Calls("DELETE", "/V1/Session").Single().Token);
    }

    [Fact]
    public async Task SignOutAsync_ends_the_session_and_the_next_call_signs_in_again()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Tenants", _ => FakeNetBrain.Ok("\"tenants\":[]"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainService service = await client.GetServiceAsync(Ct);
        await service.Tenants.GetAllAsync(Ct);

        await client.SignOutAsync(Ct);
        await service.Tenants.GetAllAsync(Ct);

        Assert.Equal(2, fake.Logins);
        Assert.Single(fake.Calls("DELETE", "/V1/Session"));
    }

    [Fact]
    public async Task No_log_record_carries_the_password_or_the_token()
    {
        FakeLogCollector collector = new();
        using ILoggerFactory logging = LoggerFactory.Create(b => b.SetMinimumLevel(LogLevel.Trace).AddProvider(new FakeLoggerProvider(collector)));
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Tenants", _ => FakeNetBrain.Refuse(795003, "Insufficient permissions"));
        await using NetBrainClient client = fake.Builder(logging).WithServiceVersion(NetBrainServiceVersion.R13).Build();

        await Assert.ThrowsAsync<NetBrainApiException>(async () => await (await client.GetServiceAsync(Ct)).Tenants.GetAllAsync(Ct));

        Assert.NotEmpty(collector.GetSnapshot());
        Assert.All(collector.GetSnapshot(), record =>
        {
            Assert.DoesNotContain("s3cret-pass", record.Message, StringComparison.Ordinal);
            Assert.DoesNotContain("fake-token", record.Message, StringComparison.Ordinal);
        });
        Assert.Contains(collector.GetSnapshot(), r => r.Id.Id == 1002);
    }

    [Fact]
    public void A_credential_is_refused_over_plain_http_to_another_machine()
    {
        NetBrainClientBuilder builder = NetBrainClient.CreateBuilder().WithEndpoint("http://netbrain.test").WithLogin("a", "b");

        InvalidOperationException refusal = Assert.Throws<InvalidOperationException>(builder.Build);

        Assert.Contains("unencrypted", refusal.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task OAuth_client_credentials_post_a_form_and_send_the_access_token()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Tenants", _ => FakeNetBrain.Ok("\"tenants\":[]"));
        string? form = null;
        await using NetBrainClient client = NetBrainClient.CreateBuilder()
            .WithEndpoint("https://netbrain.test")
            .WithClientSecret("svc", "very-secret")
            .WithServiceVersion(NetBrainServiceVersion.R12)
            .WithMaxRetries(0)
            .ConfigureHttpClientBuilder(http => http.ConfigurePrimaryHttpMessageHandler(() => new OAuthServer(fake, body => form = body)))
            .Build();

        await (await client.GetServiceAsync(Ct)).Tenants.GetAllAsync(Ct);

        Assert.Equal("grant_type=client_credentials&client_id=svc&client_secret=very-secret", form);
        Assert.Equal("jwt-access", fake.Calls("GET", "/V1/CMDB/Tenants").Single().Token);
        Assert.Equal(0, fake.Logins);
    }

    /// <summary>Answers the OAuth token endpoint itself and passes every other request to the fake.</summary>
    private sealed class OAuthServer(FakeNetBrain api, Action<string> form) : DelegatingHandler(api)
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (!request.RequestUri!.AbsolutePath.EndsWith("/auth/oauth2/token", StringComparison.Ordinal))
                return await base.SendAsync(request, cancellationToken);
            form(await request.Content!.ReadAsStringAsync(cancellationToken));
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{\"access_token\":\"jwt-access\",\"token_type\":\"bearer\",\"expires_in\":3599}", System.Text.Encoding.UTF8, "application/json"),
            };
        }
    }
}
