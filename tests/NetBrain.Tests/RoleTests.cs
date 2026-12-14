// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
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

        NetBrainRole all = Assert.Single(await roles.GetAllAsync(Ct));
        NetBrainRole? engineer = await roles.FindAsync("engineer", Ct);
        NetBrainRole? missing = await roles.FindAsync("Superman", Ct);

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

    [Fact]
    public async Task A_role_handle_makes_no_call_until_asked_and_then_names_its_role()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Roles", r => r.QueryValues("roleName") is ["Superman"]
            ? FakeNetBrain.Refuse(791006, "roleName Superman does not exist.")
            : FakeNetBrain.Ok("\"RoleData\":[{\"roleName\":\"Operators\",\"privileges\":[]}]"));
        fake.On("PUT", "/V1/CMDB/Roles", _ => FakeNetBrain.Ok());
        fake.On("DELETE", "/V1/CMDB/Roles/Operators", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainRolesClient roles = (await client.GetServiceAsync(Ct)).Roles;
        int before = fake.Requests.Count;

        NetBrainRoleClient operators = roles["Operators"];

        Assert.Equal(before, fake.Requests.Count);
        Assert.Equal(("Operators", "Operators"), (operators.RoleName, operators.ToString()));
        Assert.Throws<ArgumentException>(() => roles[""]);
        Assert.Equal("Operators", (await operators.GetAsync(Ct)).Name);
        Assert.Equal("Operators", (await operators.FindAsync(Ct))?.Name);
        await operators.UpdateAsync(description: "Night shift", cancellationToken: Ct);
        await operators.DeleteAsync(Ct);
        Assert.Null(await roles["Superman"].FindAsync(Ct));
        NetBrainNotFoundException missing = await Assert.ThrowsAsync<NetBrainNotFoundException>(() => roles["Superman"].GetAsync(Ct));
        Assert.Contains("Superman", missing.Message, StringComparison.Ordinal);
        Assert.Equal("{\"roleName\":\"Operators\",\"description\":\"Night shift\"}", fake.Calls("PUT", "/V1/CMDB/Roles").Single().Body);
        Assert.Single(fake.Calls("DELETE", "/V1/CMDB/Roles/Operators"));
    }
}
