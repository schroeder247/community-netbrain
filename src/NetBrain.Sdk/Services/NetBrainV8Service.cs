// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Benchmark;
using Community.NetBrain.Devices;
using Community.NetBrain.Http;
using Community.NetBrain.Paths;
using Community.NetBrain.Tenants;

namespace Community.NetBrain.Services;

/// <summary>
/// The service for NetBrain 7.1 to 8.03, R10 and R10.0a: the core, with the calls R10.1 later changed in their 8.x form.
/// </summary>
public class NetBrainV8Service : NetBrainService
{
    private readonly NetBrainV8DevicesClient _devices;
    private readonly NetBrainV8BenchmarkClient _benchmark;
    private readonly NetBrainV8PathsClient _paths;
    private readonly NetBrainV8TenantsClient _tenants;

    /// <summary>Initializes a service for a mock, which overrides the members it uses.</summary>
    protected NetBrainV8Service()
    {
        _devices = null!;
        _benchmark = null!;
        _paths = null!;
        _tenants = null!;
    }

    internal NetBrainV8Service(NetBrainTransport transport)
        : base(transport, NetBrainServiceVersion.V8)
    {
        _devices = new NetBrainV8DevicesClient(transport);
        _benchmark = new NetBrainV8BenchmarkClient(transport);
        _paths = new NetBrainV8PathsClient(transport);
        _tenants = new NetBrainV8TenantsClient(transport);
    }

    /// <summary>Gets the device inventory calls, in their 8.x form.</summary>
    public override NetBrainV8DevicesClient Devices => _devices;

    /// <summary>Gets the benchmark task calls, in their 8.x form.</summary>
    public override NetBrainV8BenchmarkClient Benchmark => _benchmark;

    /// <summary>Gets the path calculation calls, in their 8.x form.</summary>
    public override NetBrainV8PathsClient Paths => _paths;

    /// <summary>Gets the tenant and domain calls, creating and changing them in their 8.x form.</summary>
    public override NetBrainV8TenantsClient Tenants => _tenants;
}
