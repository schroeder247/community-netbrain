// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Catalog;
using Community.NetBrain.Http;
using Xunit;

namespace Community.NetBrain.Tests;

/// <summary>The product version's date and the endpoint catalog's methods, typed on the BCL (ADR 0009 §1).</summary>
public sealed class ProductVersionTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData("\"Mon Oct 14 15:34:19 2019 +0800\"", "2019-10-14T15:34:19+08:00")]
    [InlineData("\"Thu Jan 9 17:58:47 2020 -0500\"", "2020-01-09T17:58:47-05:00")]
    [InlineData("\"2020-01-09T22:58:47Z\"", "2020-01-09T22:58:47+00:00")]
    [InlineData("\"\"", null)]
    [InlineData("\"unknown\"", null)]
    public async Task The_build_date_is_read_in_git_s_form_or_any_other_and_is_null_when_none(string date, string? expected)
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/System/ProductVersion", _ => FakeNetBrain.Ok("\"productVersion\":\"8.02\",\"softwareVersion\":\"8.0.2\",\"date\":" + date));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.V8).Build();

        NetBrainProductVersion version = await (await client.GetServiceAsync(Ct)).GetProductVersionAsync(Ct);

        Assert.Equal(expected is null ? null : DateTimeOffset.Parse(expected, System.Globalization.CultureInfo.InvariantCulture), version.Date);
        Assert.Equal("8.02", version.ProductVersion);
    }

    [Fact]
    public void A_moment_in_git_s_form_keeps_its_offset() =>
        Assert.Equal(new DateTimeOffset(2019, 10, 14, 15, 34, 19, TimeSpan.FromHours(8)), NetBrainValues.Moment("Mon Oct 14 15:34:19 2019 +0800")!.Value);

    [Fact]
    public void Every_catalogued_endpoint_has_one_of_the_BCL_s_methods_and_is_found_by_it()
    {
        HttpMethod[] known = [HttpMethod.Get, HttpMethod.Post, HttpMethod.Put, HttpMethod.Delete, HttpMethod.Patch];
        NetBrainEndpoint groups = NetBrainEndpointCatalog.Default.Find(new HttpMethod("get"), "/V1/CMDB/DeviceGroups")!;

        Assert.All(NetBrainEndpointCatalog.Default, e => Assert.Contains(e.Method, known));
        Assert.Same(HttpMethod.Get, groups.Method);
        Assert.Null(NetBrainEndpointCatalog.Default.Find(HttpMethod.Patch, "/V1/CMDB/DeviceGroups"));
    }
}
