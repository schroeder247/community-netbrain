// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Benchmark;
using Community.NetBrain.Http;
using Community.NetBrain.NetworkSettings;
using Community.NetBrain.Paths;
using Community.NetBrain.Sites;
using Community.NetBrain.Tenants;
using Community.NetBrain.TriggeredAutomation;
using Community.NetBrain.Users;

namespace Community.NetBrain.Services;

/// <summary>
/// The service for R10.1 to R11.1b, the base of the modern line: every later family's service derives from it. R10.1 is
/// NetBrain's one breaking release (tenants and domains on <c>/V3</c>; Calculate Path, Shared Device Settings and
/// Trigger Run redesigned; TAF added; licence templates and automation resource sharing added). R11.1a added the sync of AD
/// and LDAP users.
/// </summary>
public class NetBrainR11Service : NetBrainService
{
    private readonly NetBrainR11SitesClient _sites;
    private readonly NetBrainR11BenchmarkClient _benchmark;
    private readonly NetBrainR11PathsClient _paths;
    private readonly NetBrainR11UsersClient _users;
    private readonly NetBrainR11TenantsClient _tenants;
    private readonly NetBrainR11NetworkSettingsClient _networkSettings;
    private readonly NetBrainTriggeredAutomationClient _triggeredAutomation;

    /// <summary>Initializes a service for a mock, which overrides the members it uses.</summary>
    protected NetBrainR11Service()
    {
        _sites = null!;
        _benchmark = null!;
        _paths = null!;
        _users = null!;
        _tenants = null!;
        _networkSettings = null!;
        _triggeredAutomation = null!;
    }

    internal NetBrainR11Service(NetBrainTransport transport)
        : this(transport, NetBrainServiceVersion.R11)
    {
    }

    private protected NetBrainR11Service(NetBrainTransport transport, NetBrainServiceVersion version)
        : base(transport, version)
    {
        _sites = new NetBrainR11SitesClient(transport);
        _benchmark = new NetBrainR11BenchmarkClient(transport);
        _paths = new NetBrainR11PathsClient(transport);
        _users = new NetBrainR11UsersClient(transport);
        _tenants = version >= NetBrainServiceVersion.R12 ? new NetBrainR12TenantsClient(transport) : new NetBrainR11TenantsClient(transport);
        _networkSettings = version >= NetBrainServiceVersion.R12 ? new NetBrainR12NetworkSettingsClient(transport) : new NetBrainR11NetworkSettingsClient(transport);
        _triggeredAutomation = new NetBrainTriggeredAutomationClient(transport);
    }

    /// <summary>Gets the site calls, with site properties and dynamic search (R11.1a and later).</summary>
    public override NetBrainR11SitesClient Sites => _sites;

    /// <summary>Gets the benchmark task calls, with the run results device by device.</summary>
    public override NetBrainR11BenchmarkClient Benchmark => _benchmark;

    /// <summary>Gets the path calculation calls, with a calculation's state, waiting for it, and Path Browser.</summary>
    public override NetBrainR11PathsClient Paths => _paths;

    /// <summary>Gets the user calls, with the sync of AD and LDAP users.</summary>
    public override NetBrainR11UsersClient Users => _users;

    /// <summary>Gets the tenant and domain calls, with licence templates, the system's licence and the sharing of automation resources.</summary>
    public override NetBrainR11TenantsClient Tenants => _tenants;

    /// <summary>Gets the network setting calls, with the Telnet/SSH logins listed and the devices that use them (R11.1 and later).</summary>
    public override NetBrainR11NetworkSettingsClient NetworkSettings => _networkSettings;

    /// <summary>Gets the Triggered Automation Framework (TAF) calls: diagnoses triggered from third-party events, their results and incidents.</summary>
    public virtual NetBrainTriggeredAutomationClient TriggeredAutomation => _triggeredAutomation;
}
