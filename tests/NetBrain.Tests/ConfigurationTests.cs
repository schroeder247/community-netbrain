// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Community.NetBrain.Tests;

/// <summary>Sets a client up from configuration, as <c>appsettings.json</c> and the environment would.</summary>
public sealed class ConfigurationTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static IConfigurationSection Section(params (string Key, string Value)[] values) =>
        new ConfigurationBuilder().AddInMemoryCollection(values.Select(v => KeyValuePair.Create<string, string?>("NetBrain:" + v.Key, v.Value)))
            .Build().GetSection("NetBrain");

    [Fact]
    public async Task A_section_sets_up_a_registered_client()
    {
        using FakeNetBrain fake = new();
        ServiceCollection services = new();
        services.AddNetBrainClient(Section(("Endpoint", "netbrain.test"), ("ServiceVersion", "r13"), ("Timeout", "00:00:30"),
                ("Credential:ClientId", "app"), ("Credential:ClientSecret", "s3cret")),
            netbrain => netbrain.WithMaxRetries(0).ConfigureHttpClientBuilder(http => http.ConfigurePrimaryHttpMessageHandler(() => fake)));
        await using ServiceProvider provider = services.BuildServiceProvider();

        NetBrainClient client = provider.GetRequiredService<NetBrainClient>();

        Assert.Equal(new Uri("https://netbrain.test"), client.Endpoint);
        // The family is pinned by the section, so nothing asks the server.
        Assert.IsType<NetBrainR13Service>(await client.GetServiceAsync(Ct));
        Assert.Empty(fake.Requests);
    }

    [Fact]
    public void A_named_client_reads_its_own_section()
    {
        ServiceCollection services = new();
        services.AddNetBrainClient("lab", Section(("Endpoint", "https://nb-lab.test"), ("Credential:Token", "t0ken")));
        using ServiceProvider provider = services.BuildServiceProvider();

        Assert.Equal(new Uri("https://nb-lab.test"), provider.GetRequiredKeyedService<NetBrainClient>("lab").Endpoint);
    }

    [Fact]
    public void Lesson_5_reads_the_client_from_appsettings()
    {
        IConfiguration configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["NetBrain:Endpoint"] = "netbrain.example.com",
            ["NetBrain:TenantName"] = "Initial Tenant",
            ["NetBrain:DomainName"] = "Production",
            ["NetBrain:Credential:ClientId"] = "automation",
            ["NetBrain:Credential:ClientSecret"] = "from-the-environment",
        }).Build();
        using ServiceProvider provider = Samples.Production.FromConfiguration(configuration);

        Assert.Equal(new Uri("https://netbrain.example.com"), provider.GetRequiredService<NetBrainClient>().Endpoint);
    }

    [Theory]
    [InlineData("Credential:UserName", "Credential:ClientId", "more than one way")]
    [InlineData("Credential:UserName", "Endpoint", "both UserName and Password")]
    [InlineData("ServiceVersion", "Endpoint", "V8, R11, R12 or R13")]
    [InlineData("DomainName", "Endpoint", "without its tenant")]
    [InlineData("Timeout", "Endpoint", "positive time")]
    public void A_section_that_does_not_make_sense_says_what_is_wrong(string key, string other, string says)
    {
        IConfigurationSection section = Section((key, "nonsense"), (other, "netbrain.test"));

        InvalidOperationException failure = Assert.Throws<InvalidOperationException>(() => NetBrainClient.CreateBuilder().WithConfiguration(section));

        Assert.Contains(says, failure.Message, StringComparison.Ordinal);
        Assert.StartsWith("NetBrain", failure.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("timeout")]
    [InlineData("retries")]
    [InlineData("relative")]
    [InlineData("family")]
    public void Options_set_through_Configure_are_checked_as_the_With_methods_check_them(string wrong)
    {
        NetBrainClientBuilder builder = NetBrainClient.CreateBuilder().WithEndpoint("https://netbrain.test").WithLogin("automation", "s3cret-pass")
            .Configure(options =>
            {
                switch (wrong)
                {
                    case "timeout":
                        options.Timeout = TimeSpan.Zero;
                        break;
                    case "retries":
                        options.MaxRetries = 50;
                        break;
                    case "relative":
                        options.Endpoint = new Uri("netbrain", UriKind.Relative);
                        break;
                    default:
                        options.ServiceVersion = (NetBrainServiceVersion)99;
                        break;
                }
            });

        Assert.Throws<InvalidOperationException>(builder.Build);
    }
}
