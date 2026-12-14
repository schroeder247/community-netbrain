// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Reflection;
using System.Runtime.CompilerServices;
using Community.NetBrain.Benchmark;
using Community.NetBrain.Devices;
using Community.NetBrain.Discovery;
using Community.NetBrain.Plugins;
using SmaPowerShell = System.Management.Automation.PowerShell;
using Xunit;

namespace Community.NetBrain.PowerShell.Tests;

/// <summary>The SDK's factories called from a script, as the help examples call them.</summary>
public sealed class ScriptCallTests
{
    [Fact]
    public void Every_params_parameter_of_the_SDK_is_an_array_which_PowerShell_binds()
    {
        // PowerShell binds the trailing arguments of a call to a params array; a params collection (C# 13) it does not.
        string[] collections = [.. typeof(NetBrainClient).Assembly.GetExportedTypes()
            .SelectMany(static t => t.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            .SelectMany(static m => m.GetParameters().Select(p => (Method: m, Parameter: p)))
            .Where(static x => x.Parameter.IsDefined(typeof(ParamCollectionAttribute), false))
            .Select(static x => x.Method.DeclaringType!.Name + "." + x.Method.Name + "(" + x.Parameter.Name + ")")];

        Assert.Empty(collections);
    }

    [Fact]
    public void Schedules_scopes_and_queries_are_built_from_text_as_the_help_examples_build_them()
    {
        using SmaPowerShell shell = SmaPowerShell.Create();
        shell.AddScript("""
            [Community.NetBrain.Discovery.NetBrainDiscoverySchedule]::Daily(1, '02:30', '14:00')
            [Community.NetBrain.Plugins.NetBrainPluginFrequency]::Weekly(1, @('Monday', 'Friday'), '08:00')
            [Community.NetBrain.Plugins.NetBrainPluginFrequency]::Monthly(15, @(1, 7), '08:00')
            [Community.NetBrain.Benchmark.NetBrainBenchmarkScope]::Sites('My Network/US', 'My Network/EU')
            ([Community.NetBrain.Devices.NetBrainDeviceQuery]@{}).WithHostname('core1', 'core2').WithManagementIp('10.0.0.1')
            """);

        object[] built = [.. shell.Invoke().Select(static o => o.BaseObject)];

        Assert.False(shell.HadErrors, string.Join(Environment.NewLine, shell.Streams.Error));
        NetBrainDiscoverySchedule daily = Assert.IsType<NetBrainDiscoverySchedule>(built[0]);
        Assert.Equal([new TimeOnly(2, 30), new TimeOnly(14, 0)], daily.StartTimes);
        NetBrainPluginFrequency weekly = Assert.IsType<NetBrainPluginFrequency>(built[1]);
        Assert.Equal([DayOfWeek.Monday, DayOfWeek.Friday], weekly.WeekDays);
        Assert.Equal(new TimeOnly(8, 0), weekly.TimeRanges.Single().Start);
        NetBrainPluginFrequency monthly = Assert.IsType<NetBrainPluginFrequency>(built[2]);
        Assert.Equal(15, monthly.DayOfMonth);
        Assert.Equal([1, 7], monthly.Months);
        Assert.Equal(["My Network/US", "My Network/EU"], Assert.IsType<NetBrainBenchmarkScope>(built[3]).Paths);
        NetBrainDeviceQuery query = Assert.IsType<NetBrainDeviceQuery>(built[4]);
        Assert.Equal(["core1", "core2"], query.Hostnames);
        Assert.Equal([System.Net.IPAddress.Parse("10.0.0.1")], query.ManagementIps);
    }
}
