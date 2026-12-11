// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Users;
using Xunit;

namespace Community.NetBrain.Tests;

public sealed class RoleTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Roles_are_read_from_RoleData_with_privilege_names_and_a_missing_one_is_null()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Roles", r => r.QueryValues("roleName") is ["Superman"]
            ? FakeNetBrain.Refuse(791006, "roleName Superman does not exist.")
            : FakeNetBrain.Ok("""
                "RoleData":[{"roleName":"Engineer","newRoleName":null,"description":"Engineer","privileges":["manageDeviceSettings","accessToLiveNetwork"]}]
                """));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainRolesClient roles = (await client.GetServiceAsync(Ct)).Roles;

        NetBrainRole all = Assert.Single(await roles.ListAsync(Ct));
        NetBrainRole? engineer = await roles.GetAsync("engineer", Ct);
        NetBrainRole? missing = await roles.GetAsync("Superman", Ct);

        Assert.Equal(("Engineer", "Engineer"), (all.Name, all.Description));
        Assert.Equal(["manageDeviceSettings", "accessToLiveNetwork"], all.Privileges);
        Assert.Equal("Engineer", engineer?.Name);
        Assert.Null(missing);
        Assert.Equal(["engineer"], fake.Calls("GET", "/V1/CMDB/Roles")[1].QueryValues("roleName"));
    }

    [Fact]
    public async Task A_role_is_created_and_changed_with_privilege_numbers_and_the_change_goes_to_the_Roles_path()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", "/V1/CMDB/Roles", _ => FakeNetBrain.Ok());
        fake.On("PUT", "/V1/CMDB/Roles", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.V8).Build();
        NetBrainRolesClient roles = (await client.GetServiceAsync(Ct)).Roles;

        await roles.CreateAsync("NOC", "Night shift", [NetBrainPrivilege.DomainManagement, NetBrainPrivilege.AccessLiveNetwork], Ct);
        await roles.UpdateAsync("NOC", newRoleName: "NOC 24x7", cancellationToken: Ct);

        Assert.Equal("{\"roleName\":\"NOC\",\"description\":\"Night shift\",\"privileges\":[2,15]}", fake.Calls("POST", "/V1/CMDB/Roles").Single().Body);
        Assert.Equal("{\"roleName\":\"NOC\",\"newRoleName\":\"NOC 24x7\"}", fake.Calls("PUT", "/V1/CMDB/Roles").Single().Body);
        Assert.Empty(fake.Calls("PUT", "/V1/CMDB/Path/Calculation"));
    }

    [Fact]
    public async Task A_role_is_deleted_by_name_in_the_path()
    {
        using FakeNetBrain fake = new();
        fake.On("DELETE", "/V1/CMDB/Roles/Test Role", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R12).Build();

        await (await client.GetServiceAsync(Ct)).Roles.DeleteAsync("Test Role", Ct);

        Assert.Single(fake.Calls("DELETE", "/V1/CMDB/Roles/Test Role"));
    }
}
