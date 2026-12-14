// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Linq.Expressions;
using System.Net;

namespace Community.NetBrain.Devices;

/// <summary>
/// Represents which devices to list; everything in it is matched by NetBrain, never on this machine. Build it fluently
/// (<c>new NetBrainDeviceQuery().WithAttribute("vendor", "Cisco")</c>) or with LINQ
/// (<c>.Where(d =&gt; d.Vendor == "Cisco" &amp;&amp; d.Site == site)</c>). Each method answers a new query.
/// </summary>
public sealed record NetBrainDeviceQuery
{
    private static readonly Dictionary<string, string> s_none = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Gets the hostnames to match; empty for any.</summary>
    public IReadOnlyList<string> Hostnames { get; private init; } = [];

    /// <summary>Gets the management IP addresses to match; empty for any.</summary>
    public IReadOnlyList<IPAddress> ManagementIps { get; private init; } = [];

    /// <summary>Gets the attribute values to match, all of them (NetBrain's <c>filter</c>, an AND of equalities).</summary>
    public IReadOnlyDictionary<string, string> Attributes { get; private init; } = s_none;

    /// <summary>Gets whether hostnames match without regard to case.</summary>
    public bool IgnoreCase { get; private init; }

    /// <summary>Gets whether every attribute of each device is returned, customized ones included (<c>fullattr=1</c>).</summary>
    public bool AllAttributes { get; private init; }

    /// <summary>Gets how many devices to ask for per page. The default is 100.</summary>
    public int PageSize { get; private init; } = 100;

    /// <summary>Answers this query, also matching <paramref name="hostnames"/>.</summary>
    /// <param name="hostnames">The hostnames.</param>
    /// <returns>The new query.</returns>
    public NetBrainDeviceQuery WithHostname(params string[] hostnames)
    {
        ArgumentNullException.ThrowIfNull(hostnames);
        return this with { Hostnames = [.. Hostnames, .. hostnames] };
    }

    /// <summary>Answers this query, also matching <paramref name="addresses"/>.</summary>
    /// <param name="addresses">The management IP addresses.</param>
    /// <returns>The new query.</returns>
    public NetBrainDeviceQuery WithManagementIp(params IPAddress[] addresses)
    {
        ArgumentNullException.ThrowIfNull(addresses);
        return this with { ManagementIps = [.. ManagementIps, .. addresses] };
    }

    /// <summary>Answers this query, also requiring attribute <paramref name="name"/> to equal <paramref name="value"/>.</summary>
    /// <param name="name">NetBrain's attribute name, such as <c>vendor</c>, <c>site</c> or a customized attribute.</param>
    /// <param name="value">The value; a site is its full path.</param>
    /// <returns>The new query.</returns>
    public NetBrainDeviceQuery WithAttribute(string name, string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(value);
        Dictionary<string, string> attributes = new(Attributes, StringComparer.OrdinalIgnoreCase) { [name] = value };
        return this with { Attributes = attributes };
    }

    /// <summary>
    /// Answers this query, also matching <paramref name="predicate"/>, translated to what NetBrain filters by: equality
    /// (<c>==</c>) on <see cref="NetBrainDevice.Hostname"/>, <see cref="NetBrainDevice.ManagementIp"/>, the typed
    /// attributes and <see cref="NetBrainDevice.GetAttribute"/>, joined by <c>&amp;&amp;</c>, and <c>list.Contains(d.Hostname)</c>.
    /// </summary>
    /// <param name="predicate">The condition.</param>
    /// <returns>The new query.</returns>
    /// <exception cref="NotSupportedException">The condition uses something NetBrain cannot filter by; the message names what it can.</exception>
    public NetBrainDeviceQuery Where(Expression<Func<NetBrainDevice, bool>> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);
        return NetBrainDeviceFilter.Apply(this, predicate);
    }

    /// <summary>Answers this query, matching hostnames without regard to case.</summary>
    /// <returns>The new query.</returns>
    public NetBrainDeviceQuery IgnoringCase() => this with { IgnoreCase = true };

    /// <summary>Answers this query, returning every attribute of each device.</summary>
    /// <returns>The new query.</returns>
    public NetBrainDeviceQuery WithAllAttributes() => this with { AllAttributes = true };

    /// <summary>The smallest page NetBrain answers: every release refuses a <c>limit</c> below 10.</summary>
    public const int MinimumPageSize = 10;

    /// <summary>The largest page NetBrain answers: every release refuses a <c>limit</c> above 100.</summary>
    public const int MaximumPageSize = 100;

    /// <summary>Answers this query, asking for <paramref name="size"/> devices per page.</summary>
    /// <param name="size">The page size, 10 to 100, the range every release documents for <c>limit</c>.</param>
    /// <returns>The new query.</returns>
    public NetBrainDeviceQuery WithPageSize(int size)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(size, MinimumPageSize);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(size, MaximumPageSize);
        return this with { PageSize = size };
    }
}
