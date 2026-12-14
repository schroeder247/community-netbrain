// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using SmaPowerShell = System.Management.Automation.PowerShell;
using Xunit;

namespace Community.NetBrain.PowerShell.Tests;

public sealed class DurationTransformationTests
{
    private static readonly NetBrainDurationTransformationAttribute s_seconds = new();
    private static readonly NetBrainDurationTransformationAttribute s_minutes = new(60);

    [Theory]
    [InlineData(300, 300)]
    [InlineData("300", 300)]
    [InlineData("90s", 90)]
    [InlineData("30m", 1800)]
    [InlineData("1h 30m", 5400)]
    [InlineData("00:30:00", 1800)]
    [InlineData("1d", 86400)]
    public void A_number_is_seconds_and_text_names_its_units(object input, int seconds) =>
        Assert.Equal(TimeSpan.FromSeconds(seconds), s_seconds.Transform(null!, input));

    [Fact]
    public void A_bare_number_is_in_the_parameter_s_unit_and_a_TimeSpan_passes_through()
    {
        Assert.Equal(TimeSpan.FromMinutes(30), s_minutes.Transform(null!, 30));
        Assert.Equal(TimeSpan.FromMinutes(30), s_minutes.Transform(null!, PSObject.AsPSObject(30)));
        Assert.Equal(TimeSpan.FromSeconds(45), s_minutes.Transform(null!, "45s"));
        Assert.Equal(TimeSpan.FromHours(2), s_seconds.Transform(null!, TimeSpan.FromHours(2)));
        Assert.Null(s_seconds.Transform(null!, null));
    }

    [Theory]
    [InlineData("soon")]
    [InlineData(-5)]
    public void What_is_not_a_duration_is_refused(object input) =>
        Assert.Throws<ArgumentTransformationMetadataException>(() => s_seconds.Transform(null!, input));

    [Fact]
    public void A_duration_outside_its_range_is_refused_when_bound()
    {
        using SmaPowerShell shell = ModuleHarness.Shell();
        shell.AddScript("""
            function Test-Duration {
                param([Community.NetBrain.PowerShell.NetBrainDurationTransformation()] [Community.NetBrain.PowerShell.NetBrainDurationRange(1, 3600)] [TimeSpan] $Timeout)
                $Timeout
            }
            Test-Duration -Timeout 90s
            Test-Duration -Timeout 2h
            """);

        PSObject[] output = [.. shell.Invoke()];

        Assert.Equal(TimeSpan.FromSeconds(90), Assert.Single(output).BaseObject);
        Assert.Contains(shell.Streams.Error, e => e.Exception is ParameterBindingException);
    }
}
