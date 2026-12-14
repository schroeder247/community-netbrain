// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Sites;
using Community.NetBrain.Users;
using Xunit;

namespace Community.NetBrain.Tests;

public sealed class DeviceAccessPolicyTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Policies_are_read_with_their_privileges_and_sites_and_one_is_asked_for_by_a_name_query()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/DeviceAccessPolicy", _ => FakeNetBrain.Ok("""
            "policies":[{"id":"p1","name":"Boston","description":"a policy","privileges":[1,2],"scope":{"type":1,"items":["site-1","site-2"]}}]
            """));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainDeviceAccessPoliciesClient policies = (await client.GetServiceAsync(Ct)).DeviceAccessPolicies;

        NetBrainDeviceAccessPolicy listed = Assert.Single(await policies.GetAllAsync(Ct));
        NetBrainDeviceAccessPolicy? named = await policies.FindAsync("boston", Ct);
        NetBrainDeviceAccessPolicy? other = await policies.FindAsync("Denver", Ct);

        Assert.Equal([NetBrainDeviceAccessPrivilege.ViewData, NetBrainDeviceAccessPrivilege.ExecuteNetworkChange], listed.Privileges);
        Assert.Equal(NetBrainDeviceAccessScopeType.Sites, listed.Scope?.Type);
        Assert.Equal(["site-1", "site-2"], listed.Scope?.SiteIds);
        Assert.Equal("p1", named?.Id);
        Assert.Null(other);
        Assert.Equal(["boston"], fake.Calls("GET", "/V1/CMDB/DeviceAccessPolicy")[1].QueryValues("name"));
    }

    [Fact]
    public async Task A_policy_covers_every_device_unless_sites_are_named_and_sites_are_written_as_objects()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", "/V1/CMDB/DeviceAccessPolicy", _ => FakeNetBrain.Ok());
        fake.On("PUT", "/V1/CMDB/DeviceAccessPolicy", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.V8).Build();
        NetBrainDeviceAccessPoliciesClient policies = (await client.GetServiceAsync(Ct)).DeviceAccessPolicies;

        await policies.CreateAsync(new NetBrainDeviceAccessPolicyDefinition { Name = "All", Privileges = [NetBrainDeviceAccessPrivilege.ViewData] }, Ct);
        await policies.UpdateAsync(new NetBrainDeviceAccessPolicyDefinition { Name = "Boston", Privileges = [NetBrainDeviceAccessPrivilege.ViewData], SitePaths = [new NetBrainSitePath("My Network/Boston")] }, "Boston NOC", Ct);
        ArgumentException both = await Assert.ThrowsAsync<ArgumentException>(() => policies.CreateAsync(
            new NetBrainDeviceAccessPolicyDefinition { Name = "Both", Privileges = [NetBrainDeviceAccessPrivilege.ViewData], SiteIds = ["s1"], SitePaths = [new NetBrainSitePath("My Network/A")] }, Ct));

        Assert.Equal("{\"name\":\"All\",\"privileges\":[1],\"scope\":{\"type\":0}}", fake.Calls("POST", "/V1/CMDB/DeviceAccessPolicy").Single().Body);
        Assert.Equal("{\"name\":\"Boston\",\"newName\":\"Boston NOC\",\"privileges\":[1],\"scope\":{\"type\":1,\"items\":[{\"sitePath\":\"My Network/Boston\"}]}}",
            fake.Calls("PUT", "/V1/CMDB/DeviceAccessPolicy").Single().Body);
        Assert.Equal("policy", both.ParamName);
        await Assert.ThrowsAsync<ArgumentException>(() => policies.CreateAsync(
            new NetBrainDeviceAccessPolicyDefinition { Name = "None", Privileges = [NetBrainDeviceAccessPrivilege.ViewData], SitePaths = [default] }, Ct));
        Assert.Single(fake.Calls("POST", "/V1/CMDB/DeviceAccessPolicy"));
    }

    [Fact]
    public async Task A_policy_is_deleted_by_name_in_the_path_as_NetBrain_s_examples_do()
    {
        using FakeNetBrain fake = new();
        fake.On("DELETE", "/V1/CMDB/DeviceAccessPolicy/Boston NOC", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R11).Build();

        await (await client.GetServiceAsync(Ct)).DeviceAccessPolicies.DeleteAsync("Boston NOC", Ct);

        Assert.Single(fake.Calls("DELETE", "/V1/CMDB/DeviceAccessPolicy/Boston NOC"));
        Assert.Empty(fake.Calls("DELETE", "/V1/CMDB/DeviceAccessPolicy"));
    }

    [Fact]
    public async Task A_user_s_policies_are_read_set_added_and_removed_each_with_its_own_call()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/UserDeviceAccessPolicy", _ => FakeNetBrain.Ok("\"policies\":[\"Boston\",\"Denver\"]"));
        fake.On("GET", "/V1/CMDB/UserDeviceAccessPolicy/UsersOfDeviceAccessPolicy", _ => FakeNetBrain.Ok("\"users\":[{\"authenticationServer\":\"NetBrain\",\"username\":\"admin\"}]"));
        fake.On("POST", "/V1/CMDB/UserDeviceAccessPolicy", _ => FakeNetBrain.Ok());
        fake.On("POST", "/V1/CMDB/UserDeviceAccessPolicy/AssignDeviceAccessPolicies", _ => FakeNetBrain.Ok());
        fake.On("DELETE", "/V1/CMDB/UserDeviceAccessPolicy", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainDeviceAccessPoliciesClient policies = (await client.GetServiceAsync(Ct)).DeviceAccessPolicies;

        IReadOnlyList<string> held = await policies.GetUserPoliciesAsync("jdoe", "AD", Ct);
        NetBrainUserReference holder = Assert.Single(await policies.GetPolicyUsersAsync("Boston", Ct));
        await policies.ReplaceUserPoliciesAsync("jdoe", [], cancellationToken: Ct);
        await policies.AddUserPoliciesAsync("jdoe", ["Boston"], "AD", Ct);
        await policies.RemoveUserPoliciesAsync("jdoe", ["Denver"], Ct);

        Assert.Equal(["Boston", "Denver"], held);
        Assert.Equal(("admin", "NetBrain"), (holder.UserName, holder.AuthenticationServer));
        Assert.Equal(["AD"], fake.Calls("GET", "/V1/CMDB/UserDeviceAccessPolicy").Single().QueryValues("authenticationServer"));
        Assert.Equal(["Boston"], fake.Calls("GET", "/V1/CMDB/UserDeviceAccessPolicy/UsersOfDeviceAccessPolicy").Single().QueryValues("name"));
        Assert.Equal("{\"userName\":\"jdoe\",\"policies\":[]}", fake.Calls("POST", "/V1/CMDB/UserDeviceAccessPolicy").Single().Body);
        Assert.Equal("{\"authenticationServer\":\"AD\",\"userName\":\"jdoe\",\"policies\":[\"Boston\"]}", fake.Calls("POST", "/V1/CMDB/UserDeviceAccessPolicy/AssignDeviceAccessPolicies").Single().Body);
        Assert.Equal("{\"userName\":\"jdoe\",\"policies\":[\"Denver\"]}", fake.Calls("DELETE", "/V1/CMDB/UserDeviceAccessPolicy").Single().Body);
        await Assert.ThrowsAsync<ArgumentException>(() => policies.RemoveUserPoliciesAsync("jdoe", [], Ct));
    }

    [Fact]
    public async Task A_policy_handle_makes_no_call_until_asked_and_then_names_its_policy()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/DeviceAccessPolicy", r => r.QueryValues("name") is ["Ghost"]
            ? FakeNetBrain.Ok("\"policies\":[]")
            : FakeNetBrain.Ok("\"policies\":[{\"id\":\"p1\",\"name\":\"Boston\"}]"));
        fake.On("GET", "/V1/CMDB/UserDeviceAccessPolicy/UsersOfDeviceAccessPolicy", _ => FakeNetBrain.Ok("\"users\":[{\"username\":\"jdoe\",\"authenticationServer\":\"NetBrain\"}]"));
        fake.On("DELETE", "/V1/CMDB/DeviceAccessPolicy/Boston", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainDeviceAccessPoliciesClient policies = (await client.GetServiceAsync(Ct)).DeviceAccessPolicies;
        int before = fake.Requests.Count;

        NetBrainDeviceAccessPolicyClient boston = policies["Boston"];

        Assert.Equal(before, fake.Requests.Count);
        Assert.Equal(("Boston", "Boston"), (boston.Name, boston.ToString()));
        Assert.Throws<ArgumentException>(() => policies[" "]);
        Assert.Equal("p1", (await boston.GetAsync(Ct)).Id);
        Assert.Equal("p1", (await boston.FindAsync(Ct))?.Id);
        Assert.Equal("jdoe", Assert.Single(await boston.GetPolicyUsersAsync(Ct)).UserName);
        await boston.DeleteAsync(Ct);
        Assert.Null(await policies["Ghost"].FindAsync(Ct));
        NetBrainNotFoundException missing = await Assert.ThrowsAsync<NetBrainNotFoundException>(() => policies["Ghost"].GetAsync(Ct));
        Assert.Contains("Ghost", missing.Message, StringComparison.Ordinal);
        Assert.Equal(["Boston"], fake.Calls("GET", "/V1/CMDB/UserDeviceAccessPolicy/UsersOfDeviceAccessPolicy").Single().QueryValues("name"));
        Assert.Single(fake.Calls("DELETE", "/V1/CMDB/DeviceAccessPolicy/Boston"));
    }
}
