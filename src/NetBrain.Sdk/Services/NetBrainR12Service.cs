// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Aam;
using Community.NetBrain.Adt;
using Community.NetBrain.ChangeManagement;
using Community.NetBrain.DataCenter;
using Community.NetBrain.Devices;
using Community.NetBrain.Http;
using Community.NetBrain.NetworkDefinitions;
using Community.NetBrain.NetworkSettings;
using Community.NetBrain.Search;
using Community.NetBrain.TafLite;
using Community.NetBrain.Tenants;
using Community.NetBrain.Topology;
using Community.NetBrain.Users;

namespace Community.NetBrain.Services;

/// <summary>
/// The service for R12 to R12.3a: R11's, with what R12 added: OAuth 2.0 and Token User sign-in, the neighbor and
/// One-IP topology calls, device data tables, external authentication (R12.3), TAF Lite, search, manual ADTs and AAM
/// (R12.1), Network Definitions and data center operation (R12.3), and its own forms of network settings and Change
/// Management.
/// </summary>
public class NetBrainR12Service : NetBrainR11Service
{
    private readonly NetBrainR12TopologyClient _topology;
    private readonly NetBrainR12DevicesClient _devices;
    private readonly NetBrainExternalAuthenticationClient _externalAuthentication;
    private readonly NetBrainTafLiteClient _tafLite;
    private readonly NetBrainSearchClient _search;
    private readonly NetBrainAdtClient _adt;
    private readonly NetBrainAamClient _aam;
    private readonly NetBrainNetworkDefinitionsClient _networkDefinitions;
    private readonly NetBrainDataCenterClient _dataCenter;

    /// <summary>Initializes a service for a mock, which overrides the members it uses.</summary>
    protected NetBrainR12Service()
    {
        _topology = null!;
        _devices = null!;
        _externalAuthentication = null!;
        _tafLite = null!;
        _search = null!;
        _adt = null!;
        _aam = null!;
        _networkDefinitions = null!;
        _dataCenter = null!;
    }

    internal NetBrainR12Service(NetBrainTransport transport)
        : this(transport, NetBrainServiceVersion.R12)
    {
    }

    private protected NetBrainR12Service(NetBrainTransport transport, NetBrainServiceVersion version)
        : base(transport, version)
    {
        _topology = new NetBrainR12TopologyClient(transport);
        _devices = new NetBrainR12DevicesClient(transport);
        _externalAuthentication = new NetBrainExternalAuthenticationClient(transport);
        _tafLite = new NetBrainTafLiteClient(transport);
        _search = new NetBrainSearchClient(transport);
        _adt = new NetBrainAdtClient(transport);
        _aam = new NetBrainAamClient(transport);
        _networkDefinitions = new NetBrainNetworkDefinitionsClient(transport);
        _dataCenter = new NetBrainDataCenterClient(transport);
    }

    /// <summary>Gets the topology calls, with neighbors and the One-IP table.</summary>
    public override NetBrainR12TopologyClient Topology => _topology;

    /// <summary>Gets the device inventory calls, with the current baseline's data tables.</summary>
    public override NetBrainR12DevicesClient Devices => _devices;

    /// <summary>Gets the external authentication calls (AD and LDAP servers; NetBrain documents them from R12.3).</summary>
    public virtual NetBrainExternalAuthenticationClient ExternalAuthentication => _externalAuthentication;

    /// <summary>Gets the TAF Lite calls: an ADT view's Network Intent columns run by endpoint, their results, the view's rows and result downloads.</summary>
    public virtual NetBrainTafLiteClient TafLite => _tafLite;

    /// <summary>Gets the search calls: device names matching a keyword.</summary>
    public virtual NetBrainSearchClient Search => _search;

    /// <summary>Gets the manual ADT calls (R12.1 and later): tables filled by hand, their columns and rows.</summary>
    public virtual NetBrainAdtClient Adt => _adt;

    /// <summary>Gets the AAM calls (R12.1 and later): applications, their paths and the report of their verification.</summary>
    public virtual NetBrainAamClient Aam => _aam;

    /// <summary>Gets the Network Definition calls (R12.3 and later): device types and drivers by address range.</summary>
    public virtual NetBrainNetworkDefinitionsClient NetworkDefinitions => _networkDefinitions;

    /// <summary>Gets the Data Center Operation calls: data center state and switching, front servers and their controllers, tenants moved between controllers.</summary>
    public virtual NetBrainDataCenterClient DataCenter => _dataCenter;

    /// <summary>Gets the tenant and domain calls, with the licence usage of domains.</summary>
    public override NetBrainR12TenantsClient Tenants => (NetBrainR12TenantsClient)base.Tenants;

    /// <summary>Gets the network setting calls, with every setting listed (R12.3 and later) and CLI login passwords changed.</summary>
    public override NetBrainR12NetworkSettingsClient NetworkSettings => (NetBrainR12NetworkSettingsClient)base.NetworkSettings;

    /// <summary>Gets the Change Management calls, with Change Management tasks created, run on demand and followed (R12.3 and later).</summary>
    public override NetBrainR12ChangeManagementClient ChangeManagement => (NetBrainR12ChangeManagementClient)base.ChangeManagement;
}
