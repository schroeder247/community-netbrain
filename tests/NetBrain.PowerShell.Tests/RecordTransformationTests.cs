// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Collections;
using System.Management.Automation;
using Community.NetBrain.Benchmark;
using Community.NetBrain.Tenants;
using Community.NetBrain.Triggers;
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

        NetBrainUserTenantAccess access = Assert.IsType<NetBrainUserTenantAccess>(s_tenants.Transform(null!, tenant));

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

    [Fact]
    public void Any_record_is_made_from_a_hashtable_with_its_nested_records_and_lists()
    {
        NetBrainRecordTransformationAttribute stages = new(typeof(NetBrainBenchmarkPluginStage));
        NetBrainRecordTransformationAttribute licence = new(typeof(NetBrainLicenseInfo));
        object[] input =
        [
            new Hashtable { ["ExecutionPoint"] = "AfterBenchmark", ["Plugins"] = new Hashtable { ["Path"] = "Shared/Check" } },
            new PSObject(new Hashtable { ["executionpoint"] = "BeforeBenchmark", ["RunInParallel"] = "true", ["Plugins"] = new object[] { new Hashtable { ["Path"] = "a" }, new Hashtable { ["Path"] = "b", ["Enabled"] = false } } }),
        ];

        NetBrainBenchmarkPluginStage[] made = Assert.IsType<NetBrainBenchmarkPluginStage[]>(stages.Transform(null!, input));
        NetBrainLicenseInfo granted = Assert.IsType<NetBrainLicenseInfo>(licence.Transform(null!, new Hashtable { ["Modules"] = new Hashtable { ["Name"] = "Foundation", ["Amount"] = 20 } }));

        Assert.Equal(("AfterBenchmark", "Shared/Check"), (made[0].ExecutionPoint, Assert.Single(made[0].Plugins).Path));
        Assert.Equal((true, false), (made[1].RunInParallel, made[1].Plugins[1].Enabled));
        Assert.Equal(["a", "b"], made[1].Plugins.Select(p => p.Path));
        Assert.Equal(("Foundation", 20), (Assert.Single(granted.Modules).Name, granted.Modules[0].Amount));
    }

    [Fact]
    public void A_misspelt_field_and_a_required_one_left_out_are_refused_by_name()
    {
        NetBrainRecordTransformationAttribute stages = new(typeof(NetBrainBenchmarkPluginStage));

        ArgumentTransformationMetadataException misspelt = Assert.Throws<ArgumentTransformationMetadataException>(() =>
            stages.Transform(null!, new Hashtable { ["ExecutionPoint"] = "x", ["Plugin"] = new Hashtable { ["Path"] = "p" } }));
        ArgumentTransformationMetadataException missing = Assert.Throws<ArgumentTransformationMetadataException>(() =>
            stages.Transform(null!, new Hashtable { ["ExecutionPoint"] = "x", ["Plugins"] = new Hashtable { ["Input"] = "i" } }));

        Assert.Contains("has no field 'Plugin'", misspelt.Message, StringComparison.Ordinal);
        Assert.Contains("needs its Path", missing.Message, StringComparison.Ordinal);
        Assert.Throws<ArgumentException>(() => new NetBrainRecordTransformationAttribute(typeof(string)));
    }

    [Fact]
    public void A_trigger_map_is_the_concrete_map_its_Mode_names()
    {
        NetBrainRecordTransformationAttribute maps = new(typeof(NetBrainTriggerMap));

        NetBrainTriggerDevicesMap devices = Assert.IsType<NetBrainTriggerDevicesMap>(maps.Transform(null!, new Hashtable { ["Mode"] = "MultipleDevices", ["Devices"] = new object[] { "core1", "core2" } }));
        ArgumentTransformationMetadataException modeless = Assert.Throws<ArgumentTransformationMetadataException>(() => maps.Transform(null!, new Hashtable { ["Device"] = "core1" }));

        Assert.Equal(["core1", "core2"], devices.Devices);
        Assert.Contains("needs its Mode", modeless.Message, StringComparison.Ordinal);
        Assert.Contains("SiteMap", modeless.Message, StringComparison.Ordinal);
    }
}
