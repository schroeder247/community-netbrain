// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.DataCenter;
using Community.NetBrain.NetworkDefinitions;
using Xunit;
using static Community.NetBrain.PowerShell.Tests.ModuleHarness;
using SmaPowerShell = System.Management.Automation.PowerShell;

namespace Community.NetBrain.PowerShell.Tests;

public sealed class NetworkDefinitionAndDataCenterCommandTests
{
    [Fact]
    public async Task Network_definitions_are_streamed_created_and_a_success_false_is_an_error()
    {
        using ModuleServer server = new();
        server.Answer("GET", "/V1/network-definition", "\"networkDefinitions\":[{\"ID\":\"bf94\",\"ipAddrRange\":\"172.24.31.0\",\"devSubType\":2}],\"hasMore\":false");
        server.Answer("POST", "/V1/network-definition", "\"success\":false");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R13);
        NetBrainConnection connection = await ConnectAsync(client);
        using SmaPowerShell list = Command("Get-NBNetworkDefinition", connection);
        using SmaPowerShell create = Command("New-NBNetworkDefinition", connection);
        create.AddParameter("DeviceType", "Cisco Router").AddParameter("Driver", "Cisco Router").AddParameter("IpRange", "10.0.0.0-10.0.0.255").AddParameter("Regex").AddParameter("Confirm", false);

        PSObject[] definitions = await InvokeAsync(list);
        await InvokeAsync(create);

        Assert.Equal(("bf94", "2"), (((NetBrainNetworkDefinition)Assert.Single(definitions).BaseObject).Id, ((NetBrainNetworkDefinition)definitions[0].BaseObject).DeviceType));
        Assert.Equal("{\"devSubTypeName\":\"Cisco Router\",\"devDriverName\":\"Cisco Router\",\"ipAddrRange\":\"10.0.0.0-10.0.0.255\",\"isRegx\":true}", server.Body("POST", "/V1/network-definition"));
        Assert.Equal("NetBrainRefused.Unknown", Assert.Single(create.Streams.Error).FullyQualifiedErrorId.Split(',')[0]);
    }

    [Fact]
    public async Task The_data_center_state_is_read_controllers_listed_and_tenants_moved_by_controller_with_a_high_impact_switch()
    {
        using ModuleServer server = new();
        server.Answer("GET", "/V1/data-center/status", "\"status\":0");
        server.Answer("GET", "/V1/CMDB/fsc/list", "\"items\":[{\"name\":\"FSC\",\"tenants\":[{\"id\":\"t1\",\"name\":\"Tenant1\"}],\"connected\":true}]");
        server.Answer("POST", "/V1/CMDB/fsc/transfer-tenants", "\"success\":true");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R12);
        NetBrainConnection connection = await ConnectAsync(client);
        using SmaPowerShell status = Command("Get-NBDataCenterStatus", connection);
        using SmaPowerShell controllers = Command("Get-NBFrontServerController", connection);
        using SmaPowerShell move = Command("Move-NBTenant", connection);
        move.AddParameter("SourceController", "FSC_West").AddParameter("TargetController", "FSC_East").AddParameter("Confirm", false);
        using SmaPowerShell switchOff = Command("Set-NBDataCenterStatus", connection);
        switchOff.AddParameter("State", "Inactive").AddParameter("WhatIf");

        PSObject[] state = await InvokeAsync(status);
        PSObject[] fsc = await InvokeAsync(controllers);
        await InvokeAsync(move);
        await InvokeAsync(switchOff);

        Assert.Equal(NetBrainDataCenterStatus.Inactive, Assert.Single(state).BaseObject);
        Assert.Equal("Tenant1", ((NetBrainFrontServerController)Assert.Single(fsc).BaseObject).Tenants.Single().Name);
        Assert.False(move.HadErrors, string.Join("; ", move.Streams.Error));
        Assert.Equal("{\"sourceFSC\":\"FSC_West\",\"targetFSC\":\"FSC_East\"}", server.Body("POST", "/V1/CMDB/fsc/transfer-tenants"));
        Assert.Empty(server.Calls("POST", "/V1/data-center/opr"));
        Assert.All(new[] { typeof(Commands.SetNBDataCenterStatusCommand), typeof(Commands.MoveNBTenantCommand), typeof(Commands.RemoveNBNetworkDefinitionCommand) },
            t => Assert.Equal(ConfirmImpact.High, ((CmdletAttribute)Attribute.GetCustomAttribute(t, typeof(CmdletAttribute))!).ConfirmImpact));
    }
}
