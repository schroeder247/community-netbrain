// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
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

    /// <inheritdoc/>
    public override Task<IReadOnlyList<NetBrainDevice>> GetGroupDevicesAsync(string groupPath, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(groupPath);
        return Transport.SendAsync(NetBrainRequest.Get("/V1/CMDB/Devices/GroupDevices/{groupName}").Route("groupName", groupPath),
            NetBrainJsonContext.Default.DevicesEnvelope, ToDevices, cancellationToken);
    }
}
