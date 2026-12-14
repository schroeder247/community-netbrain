// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Diagnostics.Metrics;
using Community.NetBrain.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.Metrics.Testing;
using Microsoft.Extensions.Options;
using Xunit;

namespace Community.NetBrain.Tests;

/// <summary>One builder shape in and out of dependency injection, Bind and validation (ADR 0009 §5), metrics (§8) and the health check (§9).</summary>
public sealed class ClientBuilderTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static IConfiguration Settings(params (string Key, string Value)[] values) =>
        new ConfigurationBuilder().AddInMemoryCollection(values.Select(v => new KeyValuePair<string, string?>(v.Key, v.Value))).Build();

    private static ServiceProvider Container(FakeNetBrain fake, Action<INetBrainClientBuilder>? configure = null, string? name = null)
    {
        ServiceCollection services = new();
        INetBrainClientBuilder builder = services.AddNetBrainClient(name)
            .WithEndpoint("https://netbrain.test")
            .WithLogin("automation", "s3cret-pass")
            .WithServiceVersion(NetBrainServiceVersion.R13)
            .WithMaxRetries(0)
            .ConfigureHttpClientBuilder(http => http.ConfigurePrimaryHttpMessageHandler(() => fake));
        configure?.Invoke(builder);
        services.AddHealthChecks().AddNetBrain(name);
        return services.BuildServiceProvider();
    }

    [Fact]
    public void Build_lists_every_broken_rule_at_once()
    {
        InvalidOperationException invalid = Assert.Throws<InvalidOperationException>(() => NetBrainClient.CreateBuilder().Build());

        Assert.Contains("WithEndpoint", invalid.Message, StringComparison.Ordinal);
        Assert.Contains("WithLogin", invalid.Message, StringComparison.Ordinal);
        Assert.IsType<OptionsValidationException>(invalid.InnerException);
    }

    [Fact]
    public void A_credential_over_plain_http_to_another_machine_needs_saying_so_and_a_builder_builds_once()
    {
        Assert.Throws<InvalidOperationException>(() => NetBrainClient.CreateBuilder().WithEndpoint("http://netbrain.test").WithTokenUser("t").Build());

        NetBrainClientBuilder allowed = NetBrainClient.CreateBuilder().WithEndpoint("http://netbrain.test").WithTokenUser("t").AllowUnencryptedCredentials();
        using NetBrainClient client = allowed.Build();
        Assert.Equal(new Uri("http://netbrain.test"), client.Endpoint);
        Assert.Throws<InvalidOperationException>(() => allowed.Build());
    }

    [Fact]
    public async Task Bind_reads_the_documented_keys_and_verbs_after_it_override_them()
    {
        using FakeNetBrain fake = new();
        IConfiguration settings = Settings(
            ("Endpoint", "nb.example.com"), ("UserName", "jdoe"), ("Password", "pw"), ("ServiceVersion", "r12"),
            ("Timeout", "00:00:30"), ("MaxRetries", "1"), ("Tenant", "Acme"), ("Domain", "Prod"), ("ApplicationName", "Inventory"));
        NetBrainClientOptions? seen = null;

        await using NetBrainClient client = NetBrainClient.CreateBuilder()
            .Bind(settings)
            .WithEndpoint("https://netbrain.test")
            .Configure(o => seen = o)
            .ConfigureHttpClientBuilder(http => http.ConfigurePrimaryHttpMessageHandler(() => fake))
            .Build();

        Assert.Equal(new Uri("https://netbrain.test"), client.Endpoint);
        Assert.Equal((NetBrainServiceVersion.R12, TimeSpan.FromSeconds(30), 1, "Acme", "Prod", "Inventory"),
            (seen!.ServiceVersion!.Value, seen.Timeout, seen.MaxRetries, seen.TenantName!, seen.DomainName!, seen.ApplicationName!));
        Assert.IsType<NetBrainLoginCredential>(seen.Credential);
        Assert.IsType<NetBrainR12Service>(await client.GetServiceAsync(Ct));
    }

    [Theory]
    [InlineData("ServiceVersion", "R99")]
    [InlineData("Timeout", "soon")]
    [InlineData("MaxRetries", "many")]
    [InlineData("SkipCertificateCheck", "maybe")]
    public void A_setting_of_the_wrong_kind_names_its_key(string key, string value)
    {
        FormatException wrong = Assert.Throws<FormatException>(() =>
            NetBrainClient.CreateBuilder().Bind(Settings(("Endpoint", "https://nb"), ("TokenUser", "t"), (key, value))).Build());

        Assert.Contains("'" + key + "'", wrong.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_client_from_the_container_is_shared_outlives_a_caller_s_dispose_and_signs_out_with_the_container()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/System/ProductVersion", _ => FakeNetBrain.Ok("\"productVersion\":\"13.0.1\""));
        fake.On("DELETE", "/V1/Session", _ => FakeNetBrain.Ok());
        ServiceProvider provider = Container(fake);
        NetBrainClient client = provider.GetRequiredService<NetBrainClient>();

        Assert.Same(client, provider.GetRequiredKeyedService<NetBrainClient>(Options.DefaultName));
        await client.GetProductVersionAsync(Ct);
        await client.DisposeAsync();
        await client.GetProductVersionAsync(Ct);
        Assert.Empty(fake.Calls("DELETE", "/V1/Session"));

        await provider.DisposeAsync();
        Assert.Single(fake.Calls("DELETE", "/V1/Session"));
    }

    [Fact]
    public async Task Named_clients_are_keyed_and_keep_their_own_settings()
    {
        using FakeNetBrain fake = new();
        ServiceCollection services = new();
        services.AddNetBrainClient("prod").WithEndpoint("https://prod.test").WithTokenUser("p")
            .ConfigureHttpClientBuilder(http => http.ConfigurePrimaryHttpMessageHandler(() => fake));
        services.AddNetBrainClient("lab").WithEndpoint("https://lab.test").WithTokenUser("l")
            .ConfigureHttpClientBuilder(http => http.ConfigurePrimaryHttpMessageHandler(() => fake));
        await using ServiceProvider provider = services.BuildServiceProvider();

        Assert.Equal(new Uri("https://prod.test"), provider.GetRequiredKeyedService<NetBrainClient>("prod").Endpoint);
        Assert.Equal(new Uri("https://lab.test"), provider.GetRequiredKeyedService<NetBrainClient>("lab").Endpoint);
        Assert.Null(provider.GetService<NetBrainClient>());
    }

    [Fact]
    public async Task A_host_stops_at_start_when_a_client_s_options_are_broken()
    {
        ServiceCollection services = new();
        services.AddNetBrainClient("broken").WithEndpoint("https://netbrain.test");
        await using ServiceProvider provider = services.BuildServiceProvider();

#if NET11_0_OR_GREATER
        OptionsValidationException invalid = await Assert.ThrowsAsync<OptionsValidationException>(() => provider.GetRequiredService<IAsyncStartupValidator>().ValidateAsync(Ct));
#else
        OptionsValidationException invalid = await Task.FromResult(Assert.Throws<OptionsValidationException>(() => provider.GetRequiredService<IStartupValidator>().Validate()));
#endif
        Assert.Contains(invalid.Failures, f => f.Contains("WithLogin", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Requests_sign_ins_and_sessions_are_measured_without_a_user_or_host_in_any_tag()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/System/ProductVersion", _ => FakeNetBrain.Ok("\"productVersion\":\"13.0.1\""));
        fake.On("GET", "/V1/CMDB/Sites/SiteInfo", _ => FakeNetBrain.Refuse(791006, "Site does not exist"));
        fake.On("DELETE", "/V1/Session", _ => FakeNetBrain.Ok());
        await using ServiceProvider provider = Container(fake);
        IMeterFactory meters = provider.GetRequiredService<IMeterFactory>();
        using MetricCollector<double> duration = new(meters, "Community.NetBrain", "netbrain.client.request.duration");
        using MetricCollector<long> signIns = new(meters, "Community.NetBrain", "netbrain.client.sign_ins");
        using MetricCollector<long> sessions = new(meters, "Community.NetBrain", "netbrain.client.active_sessions");
        NetBrainClient client = provider.GetRequiredService<NetBrainClient>();
        NetBrainService netbrain = await client.GetServiceAsync(Ct);

        await client.GetProductVersionAsync(Ct);
        Assert.Null(await netbrain.Sites["My Network/Nowhere"].FindAsync(Ct));
        await client.SignOutAsync(Ct);

        CollectedMeasurement<double> read = Assert.Single(duration.GetMeasurementSnapshot(), m => (string?)m.Tags["netbrain.endpoint"] == "/V1/System/ProductVersion");
        Assert.Equal(("GET", "R13"), ((string?)read.Tags["http.request.method"], (string?)read.Tags["netbrain.release_family"]));
        CollectedMeasurement<double> refused = Assert.Single(duration.GetMeasurementSnapshot(), m => (string?)m.Tags["netbrain.endpoint"] == "/V1/CMDB/Sites/SiteInfo");
        Assert.Equal("NotFound", refused.Tags["error.type"]);
        CollectedMeasurement<long> signIn = Assert.Single(signIns.GetMeasurementSnapshot());
        Assert.Equal(("login", "success"), ((string?)signIn.Tags["netbrain.credential"], (string?)signIn.Tags["netbrain.outcome"]));
        Assert.Equal([1L, -1L], sessions.GetMeasurementSnapshot().Select(m => m.Value));
        Assert.All(duration.GetMeasurementSnapshot(), m => Assert.DoesNotContain(m.Tags.Values, v => v is string s && (s.Contains("automation", StringComparison.Ordinal) || s.Contains("netbrain.test", StringComparison.Ordinal))));
    }

    [Fact]
    public async Task The_health_check_reports_the_family_and_version_or_the_failure_s_kind()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/System/ProductVersion", _ => FakeNetBrain.Ok("\"productVersion\":\"13.0.1\""));
        await using ServiceProvider provider = Container(fake);
        HealthCheckService health = provider.GetRequiredService<HealthCheckService>();

        HealthReport healthy = await health.CheckHealthAsync(Ct);
        Assert.Equal(HealthStatus.Healthy, healthy.Status);
        Assert.Equal(("13.0.1", "R13"), ((string)healthy.Entries["netbrain"].Data["netbrain.version"], (string)healthy.Entries["netbrain"].Data["netbrain.release_family"]));

        fake.On("GET", "/V1/System/ProductVersion", _ => FakeNetBrain.Refuse(795003, "No permission"));
        HealthReport failed = await health.CheckHealthAsync(Ct);
        Assert.Equal(HealthStatus.Unhealthy, failed.Status);
        Assert.Equal("Permission", failed.Entries["netbrain"].Data["error.type"]);
    }
}
