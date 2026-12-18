// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Linq.Expressions;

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
    public IReadOnlyList<string> ManagementIps { get; private init; } = [];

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
    public NetBrainDeviceQuery WithHostname(params IReadOnlyList<string> hostnames)
    {
        ArgumentNullException.ThrowIfNull(hostnames);
        return this with { Hostnames = [.. Hostnames, .. hostnames] };
    }

    /// <summary>Answers this query, also matching <paramref name="addresses"/>.</summary>
    /// <param name="addresses">The management IP addresses.</param>
    /// <returns>The new query.</returns>
    public NetBrainDeviceQuery WithManagementIp(params IReadOnlyList<string> addresses)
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

    /// <summary>
    /// Gets whether a condition given to <see cref="Where"/> contradicts itself or the query (two different values for one
    /// field, joined by <c>&amp;&amp;</c>), so that no device can match and NetBrain is not asked.
    /// </summary>
    internal bool MatchesNothing { get; private init; }

    /// <summary>Narrows the hostnames to <paramref name="hostnames"/>: a <c>&amp;&amp;</c> with what the query already names.</summary>
    internal NetBrainDeviceQuery AlsoHostname(IReadOnlyList<string> hostnames) =>
        Hostnames.Count == 0 ? this with { Hostnames = [.. hostnames] } : Narrowed(Hostnames, hostnames, IgnoreCase ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal, (q, kept) => q with { Hostnames = kept });

    /// <summary>Narrows the management addresses to <paramref name="addresses"/>: a <c>&amp;&amp;</c> with what the query already names.</summary>
    internal NetBrainDeviceQuery AlsoManagementIp(IReadOnlyList<string> addresses) =>
        ManagementIps.Count == 0 ? this with { ManagementIps = [.. addresses] } : Narrowed(ManagementIps, addresses, StringComparer.OrdinalIgnoreCase, (q, kept) => q with { ManagementIps = kept });

    /// <summary>Adds an attribute condition joined by <c>&amp;&amp;</c>: a different value for an attribute already named matches nothing.</summary>
    internal NetBrainDeviceQuery AlsoAttribute(string name, string value) =>
        Attributes.TryGetValue(name, out string? held) && !string.Equals(held, value, StringComparison.Ordinal)
            ? this with { MatchesNothing = true }
            : WithAttribute(name, value);

    private NetBrainDeviceQuery Narrowed(IReadOnlyList<string> held, IReadOnlyList<string> also, StringComparer comparer, Func<NetBrainDeviceQuery, IReadOnlyList<string>, NetBrainDeviceQuery> with)
    {
        HashSet<string> wanted = new(also, comparer);
        string[] kept = [.. held.Where(wanted.Contains).Distinct(comparer)];
        return kept.Length == 0 ? this with { MatchesNothing = true } : with(this, kept);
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
