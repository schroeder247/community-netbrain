// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.DeviceTuning;
using Xunit;
using static Community.NetBrain.PowerShell.Tests.ModuleHarness;
using SmaPowerShell = System.Management.Automation.PowerShell;

namespace Community.NetBrain.PowerShell.Tests;

public sealed class DeviceTuneCommandTests
{
    private const string Tune = "/V1/CMDB/TuneDevices";

    [Fact]
    public async Task Piped_devices_are_tuned_in_one_task_with_every_check_and_its_id_written()
    {
        using ModuleServer server = new();
        server.Answer("POST", Tune, "\"taskId\":\"t-1\",\"status\":true");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R13);
        using SmaPowerShell shell = Command("Start-NBDeviceTune", await ConnectAsync(client));

        PSObject[] output = await InvokeAsync(shell, "sw1", "sw2");

        Assert.False(shell.HadErrors, string.Join("; ", shell.Streams.Error));
        Assert.Equal("t-1", Assert.Single(output).BaseObject);
        Assert.Equal("{\"isCheckPing\":true,\"isCheckSnmp\":true,\"isCheckCliLogin\":true,\"isCheckCliEnable\":true,\"hostnames\":[\"sw1\",\"sw2\"]}", server.Body("POST", Tune));
    }

    [Fact]
    public async Task Check_narrows_the_checks_and_WhatIf_starts_nothing()
    {
        using ModuleServer server = new();
        server.Answer("POST", Tune, "\"taskId\":\"t-2\"");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.V8);
        NetBrainConnection connection = await ConnectAsync(client);
        using SmaPowerShell narrow = Command("Start-NBDeviceTune", connection);
        narrow.AddParameter("Check", new[] { "Ping" });
        using SmaPowerShell whatIf = Command("Start-NBDeviceTune", connection);
        whatIf.AddParameter("Hostname", "sw9").AddParameter("WhatIf");

        await InvokeAsync(narrow);
        await InvokeAsync(whatIf);

        Assert.Equal("{\"isCheckPing\":true,\"isCheckSnmp\":false,\"isCheckCliLogin\":false,\"isCheckCliEnable\":false}", server.Body("POST", Tune));
    }

    [Fact]
    public async Task A_running_task_s_results_are_written_with_a_warning_that_they_are_partial()
    {
        using ModuleServer server = new();
        server.Answer("GET", Tune, "\"taskId\":\"t-1\",\"status\":1,\"devices\":[{\"deviceName\":\"sw1\",\"TuneState\":{\"ping\":\"Succeeded\",\"login\":\"Failed\"}}]");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R12);
        using SmaPowerShell shell = Command("Get-NBDeviceTuneResult", await ConnectAsync(client));
        shell.AddParameter("TaskId", "t-1").AddParameter("Hostname", new[] { "sw1" });

        PSObject[] output = await InvokeAsync(shell);

        NetBrainTuneDeviceResult sw1 = Assert.IsType<NetBrainTuneDeviceResult>(Assert.Single(output).BaseObject);
        Assert.Equal(("sw1", "Succeeded", "Failed"), (sw1.DeviceName, sw1.Ping, sw1.Login));
        Assert.Contains("Running", Assert.Single(shell.Streams.Warning).Message, StringComparison.Ordinal);
    }
}
