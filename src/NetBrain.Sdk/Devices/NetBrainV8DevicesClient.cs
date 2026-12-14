// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Http;

namespace Community.NetBrain.Devices;

/// <summary>
/// The device calls of the 8.x family (7.1 to R10.0a): the group's devices are named by the group in the path
/// (<c>/V1/CMDB/Devices/GroupDevices/{groupName}</c>), where R10.1 and later take its full path as a query; a table
/// attribute's columns go in <c>subDataType</c>, where the R10.1 page names them <c>columns</c>.
/// </summary>
public class NetBrainV8DevicesClient : NetBrainDevicesClient
{
    /// <summary>Initializes a client for a mock, which overrides the members it uses.</summary>
    protected NetBrainV8DevicesClient()
    {
    }

    internal NetBrainV8DevicesClient(NetBrainTransport transport)
        : base(transport)
    {
    }

    /// <inheritdoc/>
    public override Task CreateAttributeAsync(NetBrainAttributeDefinition attribute, CancellationToken cancellationToken = default) =>
        SendCreateAttributeAsync(attribute, columnsInSubDataType: true, cancellationToken);

    /// <summary>Answers the devices in a device group (<c>GET /V1/CMDB/Devices/GroupDevices/{groupName}</c>).</summary>
    /// <param name="groupPath">The group's name, or its full path such as <c>Shared Device Groups/Core</c>, whose last part the 8.x path takes.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The devices (id, hostname and management address).</returns>
    public override Task<IReadOnlyList<NetBrainDevice>> GetGroupDevicesAsync(string groupPath, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(groupPath);
        // 8.x names the group in the path by its name alone; R10.1 and later take the full path as a query.
        string trimmed = groupPath.TrimEnd('/');
        string name = trimmed[(trimmed.AsSpan().LastIndexOf('/') + 1)..];
        return Transport.SendAsync(NetBrainRequest.Get("/V1/CMDB/Devices/GroupDevices/{groupName}").Route("groupName", name),
            NetBrainJsonContext.Default.DevicesEnvelope, ToDevices, cancellationToken);
    }

    /// <inheritdoc/>
    /// <exception cref="NetBrainVersionException">The query filters on the device type, which 8.x cannot filter on (<c>subTypeName</c> arrived in R10.1).</exception>
    public override IAsyncEnumerable<NetBrainDevice> EnumerateAsync(NetBrainDeviceQuery? query = null, CancellationToken cancellationToken = default) =>
        query is not null && query.Attributes.ContainsKey("subTypeName")
            ? throw new NetBrainVersionException("The 8.x family cannot filter devices by type (subTypeName arrived in R10.1): filter DeviceType from the results.")
            : base.EnumerateAsync(query, cancellationToken);
}
