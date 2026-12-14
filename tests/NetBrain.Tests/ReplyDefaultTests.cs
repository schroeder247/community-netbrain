// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Services;
using Community.NetBrain.Tenants;
using Community.NetBrain.Users;
using Xunit;

namespace Community.NetBrain.Tests;

/// <summary>
/// A field a reply leaves out reads as the record's default, never as <see langword="null"/> where the type says it
/// cannot be: on .NET 10 the JSON source generator sets an init-only property the reply omits to null, overwriting its
/// initializer, where .NET 11 leaves it alone. These run on both.
/// </summary>
public sealed class ReplyDefaultTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task A_role_without_privileges_has_an_empty_list()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Roles", _ => FakeNetBrain.Ok("\"RoleData\":[{\"roleName\":\"Viewer\"}]"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();

        NetBrainRole role = Assert.Single(await (await client.GetServiceAsync(Ct)).Roles.GetAllAsync(Ct));

        Assert.NotNull(role.Privileges);
        Assert.Empty(role.Privileges);
    }

    [Fact]
    public async Task Tenants_and_domains_without_names_have_empty_ones()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Tenants", _ => FakeNetBrain.Ok("\"tenants\":[{\"tenantId\":\"t-1\"}]"));
        fake.On("GET", "/V1/CMDB/Domains", _ => FakeNetBrain.Ok("\"domains\":[{\"domainId\":\"d-1\"}]"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.V8).Build();
        NetBrainTenantsClient tenants = (await client.GetServiceAsync(Ct)).Tenants;

        NetBrainTenant tenant = Assert.Single(await tenants.GetAllAsync(Ct));
        NetBrainDomain domain = Assert.Single(await tenants.GetDomainsAsync("t-1", Ct));

        Assert.Equal(("t-1", string.Empty), (tenant.Id, tenant.Name));
        Assert.Equal(("d-1", string.Empty, string.Empty), (domain.Id, domain.Name, domain.TenantId));
    }

    [Fact]
    public async Task An_external_authentication_without_its_server_object_has_an_empty_one()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/ExternalAuthtication", _ => FakeNetBrain.Ok("\"externalAuth\":{\"id\":\"ea-1\",\"alias\":\"corp-ldap\",\"type\":2}"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();

        NetBrainExternalAuthentication? found = await (await client.GetServiceAsync<NetBrainR12Service>(Ct)).ExternalAuthentication.GetAsync("corp-ldap", Ct);

        Assert.NotNull(found?.Server);
        Assert.Equal(string.Empty, found.Server.Address);
    }
}
