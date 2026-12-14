// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Net;
using Community.NetBrain.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;
using Xunit;

namespace Community.NetBrain.Tests;

/// <summary>How the transport behaves when NetBrain, the network or the caller misbehaves.</summary>
public sealed class TransportFaultTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task A_call_that_outlives_its_timeout_is_a_TimeoutException_on_the_injected_clock()
    {
        FakeTimeProvider time = new();
        using HangingHandler handler = new();
        await using NetBrainClient client = NetBrainClient.CreateBuilder()
            .WithEndpoint("https://netbrain.test")
            .WithTokenUser("token")
            .WithServiceVersion(NetBrainServiceVersion.R13)
            .WithMaxRetries(0)
            .WithTimeout(TimeSpan.FromMinutes(10))
            .UseTimeProvider(time)
            .ConfigureHttpClientBuilder(http => http.ConfigurePrimaryHttpMessageHandler(() => handler))
            .Build();

        Task<NetBrainProductVersion> call = client.GetProductVersionAsync(Ct);
        await handler.Entered.WaitAsync(Ct);
        time.Advance(TimeSpan.FromMinutes(11));

        TimeoutException timeout = await Assert.ThrowsAsync<TimeoutException>(() => call);
        Assert.Contains("/V1/System/ProductVersion", timeout.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_sign_in_whose_working_domain_cannot_be_applied_ends_the_session_it_opened()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Tenants", _ => FakeNetBrain.Ok("\"tenants\":[{\"tenantId\":\"t1\",\"tenantName\":\"Initial Tenant\"}]"));
        await using NetBrainClient client = fake.Builder().WithDomain("Missing").WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainService service = await client.GetServiceAsync(Ct);

        await Assert.ThrowsAsync<NetBrainNotFoundException>(async () => await service.DeviceGroups.GetAllAsync(Ct));

        Assert.Equal("fake-token-1", Assert.Single(fake.Calls("DELETE", "/V1/Session")).Token);
    }

    [Fact]
    public async Task DisposeAsync_completes_when_signing_out_answers_something_that_is_not_JSON()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/DeviceGroups", _ => FakeNetBrain.Ok("\"deviceGroups\":[]"));
        fake.On("DELETE", "/V1/Session", _ => (HttpStatusCode.OK, "<html>Maintenance</html>"));
        NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        await (await client.GetServiceAsync(Ct)).DeviceGroups.GetAllAsync(Ct);

        await client.DisposeAsync();

        Assert.Single(fake.Calls("DELETE", "/V1/Session"));
    }

    [Theory]
    [InlineData(".")]
    [InlineData("..")]
    public async Task A_dot_segment_is_refused_before_anything_is_sent(string name)
    {
        using FakeNetBrain fake = new();
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();

        await Assert.ThrowsAsync<ArgumentException>(async () => await (await client.GetServiceAsync(Ct)).Benchmark.DeleteAsync(name, Ct));

        Assert.DoesNotContain(fake.Requests, r => r.Method == "DELETE");
    }

    [Theory]
    [InlineData("{\"statusCode\":\"791006\",\"statusDescription\":\"No such site.\"}")]
    [InlineData("{\"statusCode\":791006,\"statusDescription\":\"No such site.\"}")]
    public async Task A_status_code_written_as_text_or_a_number_is_a_refusal_on_an_untyped_call(string reply)
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Sites/ChildSites", _ => (HttpStatusCode.OK, reply));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainService service = await client.GetServiceAsync(Ct);

        NetBrainApiException refusal = await Assert.ThrowsAsync<NetBrainApiException>(async () =>
            await service.SendAsync(HttpMethod.Get, "/V1/CMDB/Sites/ChildSites", [new("sitePath", "My Network/Gone")], cancellationToken: Ct));

        Assert.Equal((791006, NetBrainApiErrorKind.NotFound, "No such site."), (refusal.StatusCode, refusal.Kind, refusal.StatusDescription));
    }

    [Theory]
    [InlineData(795026, 403, NetBrainApiErrorKind.Permission)]
    [InlineData(795011, 200, NetBrainApiErrorKind.Validation)]
    [InlineData(799999, 403, NetBrainApiErrorKind.Permission)]
    [InlineData(799999, 404, NetBrainApiErrorKind.NotFound)]
    [InlineData(799999, 200, NetBrainApiErrorKind.Unknown)]
    [InlineData(0, 500, NetBrainApiErrorKind.ServerError)]
    public void A_refusal_is_classified_by_its_code_and_by_the_HTTP_status_where_the_code_says_nothing(int code, int http, NetBrainApiErrorKind expected) =>
        Assert.Equal(expected, new NetBrainApiException("refused", code, null, http, "GET", "/V1/x").Kind);

    [Fact]
    public async Task Setting_the_working_domain_on_an_ended_session_signs_in_again_once()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/DeviceGroups", _ => FakeNetBrain.Ok("\"deviceGroups\":[]"));
        fake.On("PUT", "/V1/Session/CurrentDomain", r => r.Token == "fake-token-1" ? FakeNetBrain.Refuse(795005, "Token expired.") : FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        await (await client.GetServiceAsync(Ct)).DeviceGroups.GetAllAsync(Ct);

        await client.SetWorkingDomainIdAsync("t2", "d2", Ct);

        Assert.Equal(2, fake.Logins);
        Assert.Equal("fake-token-2", fake.Calls("PUT", "/V1/Session/CurrentDomain")[^1].Token);
    }

    private sealed class HangingHandler : HttpMessageHandler
    {
        private readonly TaskCompletionSource _entered = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public Task Entered => _entered.Task;

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            _entered.TrySetResult();
            TaskCompletionSource<HttpResponseMessage> never = new(TaskCreationOptions.RunContinuationsAsynchronously);
            using CancellationTokenRegistration registration = cancellationToken.Register(() => never.TrySetCanceled(cancellationToken));
            return await never.Task.ConfigureAwait(false);
        }
    }
}
