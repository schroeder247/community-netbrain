// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Net;
using System.Text;
using Community.NetBrain.Http;
using Community.NetBrain.Interfaces;
using Community.NetBrain.Sites;
using Xunit;

namespace Community.NetBrain.Tests;

/// <summary>The value types and the lenient reads of ADR 0009 §1 and §2.</summary>
public sealed class TypedValueTests
{
    [Fact]
    public void A_site_path_knows_its_name_parent_depth_and_children()
    {
        NetBrainSitePath berlin = new("My Network/EMEA/Berlin/");

        Assert.Equal("My Network/EMEA/Berlin", berlin.ToString());
        Assert.Equal(("Berlin", "My Network/EMEA", 3), (berlin.Name, berlin.Parent.ToString(), berlin.Depth));
        Assert.Equal(["My Network", "EMEA", "Berlin"], berlin.Segments);
        Assert.Equal(berlin, NetBrainSitePath.Root.Append("EMEA").Append("Berlin"));
        Assert.True(NetBrainSitePath.Root.IsAncestorOf(berlin));
        Assert.False(berlin.IsAncestorOf(berlin));
        Assert.False(new NetBrainSitePath("My Network/EM").IsAncestorOf(berlin));
        Assert.True(NetBrainSitePath.Root.Parent.IsEmpty);
    }

    [Fact]
    public void The_empty_site_path_is_default_and_names_no_site()
    {
        NetBrainSitePath none = default;

        Assert.True(none.IsEmpty);
        Assert.Equal((string.Empty, string.Empty, 0), (none.ToString(), none.Name, none.Depth));
        Assert.Empty(none.Segments);
        Assert.Equal(new NetBrainSitePath("Solo"), none.Append("Solo"));
        Assert.Throws<ArgumentException>(() => NetBrainSiteSelector.ByPath(none));
    }

    [Theory]
    [InlineData("")]
    [InlineData("/My Network")]
    [InlineData("My Network//EMEA")]
    [InlineData("   ")]
    public void Text_that_is_not_a_site_path_is_refused(string text)
    {
        Assert.False(NetBrainSitePath.TryParse(text, out _));
        Assert.Throws<FormatException>(() => NetBrainSitePath.Parse(text));
        Assert.Throws<ArgumentException>(() => new NetBrainSitePath(text));
    }

    [Fact]
    public void A_site_path_formats_and_parses_as_IPAddress_does()
    {
        NetBrainSitePath path = NetBrainSitePath.Parse(Encoding.UTF8.GetBytes("My Network/APAC"));
        Span<char> chars = stackalloc char[32];
        Span<byte> bytes = stackalloc byte[32];

        Assert.True(path.TryFormat(chars, out int written));
        Assert.Equal("My Network/APAC", chars[..written].ToString());
        Assert.True(path.TryFormat(bytes, out int count));
        Assert.Equal("My Network/APAC", Encoding.UTF8.GetString(bytes[..count]));
        Assert.False(path.TryFormat(stackalloc char[3], out _));
        Assert.Equal(path, Parse<NetBrainSitePath>("My Network/APAC"));
        Assert.True(path == new NetBrainSitePath("My Network/APAC") && path != NetBrainSitePath.Root);
        Assert.NotEqual(path, new NetBrainSitePath("my network/apac"));
    }

    [Fact]
    public void A_server_s_stray_slashes_are_read_and_its_empty_path_is_none()
    {
        Assert.Equal("My Network/EMEA", NetBrainSitePath.FromServer("/My Network/EMEA/").ToString());
        Assert.True(NetBrainSitePath.FromServer("").IsEmpty);
        Assert.True(NetBrainSitePath.FromServer(null).IsEmpty);
    }

    [Fact]
    public void An_interface_address_keeps_its_host_beside_its_network()
    {
        NetBrainInterfaceAddress address = NetBrainInterfaceAddress.Parse("10.8.3.2/30");

        Assert.Equal((IPAddress.Parse("10.8.3.2"), 30), (address.Address, address.PrefixLength));
        Assert.Equal(IPNetwork.Parse("10.8.3.0/30"), address.Network);
        Assert.Equal("10.8.3.2/30", address.ToString());
        Assert.Equal("10.8.3.2/32", NetBrainInterfaceAddress.Parse("10.8.3.2").ToString());
        Assert.Equal("2001:db8::1/64", NetBrainInterfaceAddress.Parse("2001:db8::1/64").ToString());
        Assert.Equal(address, Parse<NetBrainInterfaceAddress>("10.8.3.2/30"));
        Assert.Equal("0.0.0.0/0", default(NetBrainInterfaceAddress).ToString());
        Span<byte> bytes = stackalloc byte[32];
        Assert.True(address.TryFormat(bytes, out int count));
        Assert.Equal("10.8.3.2/30", Encoding.UTF8.GetString(bytes[..count]));
    }

    [Theory]
    [InlineData("10.8.3.2/33")]
    [InlineData("10.8.3/24")]
    [InlineData("router/24")]
    [InlineData("")]
    public void Text_that_is_not_an_interface_address_is_refused(string text) =>
        Assert.False(NetBrainInterfaceAddress.TryParse(text, out _));

    [Fact]
    public void Addresses_are_read_only_in_full_forms()
    {
        Assert.Equal(IPAddress.Parse("10.1.1.1"), NetBrainValues.Address(" 10.1.1.1 "));
        Assert.Equal(IPAddress.Parse("::1"), NetBrainValues.Address("::1"));
        Assert.Null(NetBrainValues.Address("1.2.3"));
        Assert.Null(NetBrainValues.Address("10"));
        Assert.Null(NetBrainValues.Address(""));
        Assert.Null(NetBrainValues.Address("N/A"));
    }

    [Theory]
    [InlineData("AABB.CC80.1300")]
    [InlineData("aa:bb:cc:80:13:00")]
    [InlineData("AA-BB-CC-80-13-00")]
    [InlineData("AABBCC801300")]
    public void A_MAC_address_is_read_in_any_common_form_and_written_as_NetBrain_writes_it(string text)
    {
        System.Net.NetworkInformation.PhysicalAddress mac = NetBrainValues.Mac(text)!;

        Assert.Equal("AABB.CC80.1300", NetBrainValues.MacText(mac));
    }

    [Fact]
    public void An_empty_MAC_address_is_none() => Assert.Null(NetBrainValues.Mac(""));

    [Theory]
    [InlineData("1/25/2019 2:31:35 PM", "2019-01-25T14:31:35+00:00")]
    [InlineData("2024-03-14T21:04:26.911Z", "2024-03-14T21:04:26.9110000+00:00")]
    [InlineData("1/2/3000,12:00:00 AM", "3000-01-02T00:00:00+00:00")]
    [InlineData("1700000000", "2023-11-14T22:13:20+00:00")]
    [InlineData("1700000000123", "2023-11-14T22:13:20.1230000+00:00")]
    public void A_moment_is_read_in_every_documented_form(string text, string expected) =>
        Assert.Equal(DateTimeOffset.Parse(expected, System.Globalization.CultureInfo.InvariantCulture), NetBrainValues.Moment(text));

    [Theory]
    [InlineData("")]
    [InlineData("string")]
    [InlineData("0")]
    public void A_moment_that_is_none_or_unknown_is_null(string text) => Assert.Null(NetBrainValues.Moment(text));

    [Theory]
    [InlineData("9h 40m 34s", 9 * 3600 + 40 * 60 + 34)]
    [InlineData("67h 05m 2s", 67 * 3600 + 5 * 60 + 2)]
    [InlineData("00:00:00", 0)]
    [InlineData("1.02:03:04", 93784)]
    [InlineData("600", 600)]
    [InlineData("45s", 45)]
    public void A_duration_is_read_in_every_documented_form(string text, int seconds) =>
        Assert.Equal(TimeSpan.FromSeconds(seconds), NetBrainValues.Duration(text));

    [Theory]
    [InlineData("")]
    [InlineData("soon")]
    [InlineData("-5")]
    public void A_duration_that_is_none_or_unknown_is_null(string text) => Assert.Null(NetBrainValues.Duration(text));

    [Fact]
    public void A_network_s_host_bits_are_cleared_and_an_empty_one_is_none()
    {
        Assert.Equal(IPNetwork.Parse("10.1.1.0/24"), NetBrainValues.Network("10.1.1.7/24"));
        Assert.Null(NetBrainValues.Network(""));
        Assert.Null(NetBrainValues.Network("10.1.1.1"));
    }

    private static T Parse<T>(string text)
        where T : IParsable<T> => T.Parse(text, null);
}
