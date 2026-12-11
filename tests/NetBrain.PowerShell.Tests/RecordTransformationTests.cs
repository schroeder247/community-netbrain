// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Collections;
using System.Management.Automation;
using Community.NetBrain.Users;
using Xunit;

namespace Community.NetBrain.PowerShell.Tests;

public sealed class RecordTransformationTests
{
    private static readonly NetBrainRecordTransformationAttribute s_tenants = new(typeof(NetBrainUserTenantAccess));
    private static readonly NetBrainRecordTransformationAttribute s_groups = new(typeof(NetBrainExternalGroup));

    [Fact]
    public void A_hashtable_with_nested_lists_becomes_tenant_access_which_PowerShell_alone_cannot_make()
    {
        Hashtable tenant = new(StringComparer.OrdinalIgnoreCase)
        {
            ["tenantname"] = "Initial Tenant",
            ["Domains"] = new object[]
            {
                new Hashtable { ["DomainName"] = "Production", ["DomainRoles"] = "domainUser" },
                new PSObject(new Hashtable { ["DomainName"] = "Lab", ["DomainRoles"] = new object[] { "domainAdmin", "domainUser" } }),
            },
        };

        NetBrainUserTenantAccess access = Assert.Single((NetBrainUserTenantAccess[])s_tenants.Transform(null!, tenant)!);

        Assert.Equal(("Initial Tenant", false), (access.TenantName, access.IsTenantAdmin));
        Assert.Equal(["Production", "Lab"], access.Domains!.Select(d => d.DomainName));
        Assert.Equal(["domainAdmin", "domainUser"], access.Domains![1].DomainRoles);
    }

    [Fact]
    public void A_misspelt_field_is_refused_rather_than_dropped()
    {
        ArgumentTransformationMetadataException refusal = Assert.Throws<ArgumentTransformationMetadataException>(() =>
            s_tenants.Transform(null!, new Hashtable { ["TenantName"] = "T", ["IsAdmin"] = true }));

        Assert.Contains("'IsAdmin'", refusal.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Found_groups_and_hashtables_both_become_groups_to_admit()
    {
        object[] input =
        [
            new NetBrainExternalGroupMatch { Name = "NetOps", Path = "cn=NetOps,dc=corp", PortalOnly = true },
            new Hashtable { ["Name"] = "Admins", ["IsSystemAdmin"] = true, ["Tenants"] = new Hashtable { ["Id"] = "t1", ["Roles"] = "tenantAdmin", ["Domains"] = new Hashtable { ["Id"] = "d1" } } },
        ];

        NetBrainExternalGroup[] groups = (NetBrainExternalGroup[])s_groups.Transform(null!, input)!;

        Assert.Equal(("NetOps", "cn=NetOps,dc=corp", true), (groups[0].Name, groups[0].Path, groups[0].PortalOnly));
        Assert.Equal(("Admins", true), (groups[1].Name, groups[1].IsSystemAdmin));
        Assert.Equal("d1", Assert.Single(Assert.Single(groups[1].Tenants!).Domains!).Id);
    }
}
