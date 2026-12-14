// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Http;
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.DeviceGroups;

/// <summary>Reads and changes device groups (Device Group Management); the same in every release family.</summary>
public class NetBrainDeviceGroupsClient
{
    private readonly NetBrainTransport? _transport;

    /// <summary>Initializes a client for a mock, which overrides the members it uses.</summary>
    protected NetBrainDeviceGroupsClient()
    {
    }

    internal NetBrainDeviceGroupsClient(NetBrainTransport transport) => _transport = transport;

    private protected NetBrainTransport Transport =>
        _transport ?? throw new InvalidOperationException("This client was made for a mock; override the members the test uses.");

    /// <summary>Answers every device group the user can see.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The groups.</returns>
    public virtual Task<IReadOnlyList<NetBrainDeviceGroup>> ListAsync(CancellationToken cancellationToken = default) =>
        Transport.SendAsync(NetBrainRequest.Get("/V1/CMDB/DeviceGroups"), NetBrainJsonContext.Default.DeviceGroupsEnvelope,
            static reply => (IReadOnlyList<NetBrainDeviceGroup>)(reply.DeviceGroups ?? []), cancellationToken);

    /// <summary>Creates a device group.</summary>
    /// <param name="name">The group's name or full path, such as <c>Shared Device Groups/Core</c>.</param>
    /// <param name="type">Whether it is shared or private.</param>
    /// <param name="description">The description.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The new group's id.</returns>
    public virtual Task<string> CreateAsync(string name, NetBrainDeviceGroupType type = NetBrainDeviceGroupType.Shared, string? description = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        string kind = type switch
        {
            NetBrainDeviceGroupType.Shared => "public",
            NetBrainDeviceGroupType.Private => "private",
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, "NetBrain creates shared and private groups only."),
        };
        NetBrainRequest request = NetBrainRequest.Post("/V1/CMDB/DeviceGroups")
            .Body(new CreateDeviceGroupRequest(name, kind, description), NetBrainJsonContext.Default.CreateDeviceGroupRequest);
        return Transport.SendAsync(request, NetBrainJsonContext.Default.DeviceGroupCreatedEnvelope,
            static reply => reply.DeviceGroupId ?? throw new InvalidDataException("NetBrain created the group but sent no id."), cancellationToken);
    }

    /// <summary>Deletes a device group.</summary>
    /// <param name="groupId">The group's id.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    public virtual Task DeleteAsync(string groupId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(groupId);
        return Transport.SendAsync(NetBrainRequest.Delete("/V1/CMDB/DeviceGroups/{deviceGroupID}").Route("deviceGroupID", groupId), cancellationToken);
    }

    /// <summary>Answers the hostnames of the devices in a group.</summary>
    /// <param name="groupId">The group's id.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The hostnames.</returns>
    public virtual Task<IReadOnlyList<string>> ListMembersAsync(string groupId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(groupId);
        return Transport.SendAsync(NetBrainRequest.Get("/V1/CMDB/DeviceGroups/{deviceGroupID}/devices").Route("deviceGroupID", groupId),
            NetBrainJsonContext.Default.GroupMembersEnvelope, static reply => (IReadOnlyList<string>)(reply.Devices ?? []), cancellationToken);
    }

    /// <summary>Adds devices to a group, by hostname.</summary>
    /// <param name="groupId">The group's id.</param>
    /// <param name="hostnames">The devices.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    public virtual Task AddMembersAsync(string groupId, IReadOnlyList<string> hostnames, CancellationToken cancellationToken = default) =>
        Members(HttpMethod.Post, groupId, hostnames, cancellationToken);

    /// <summary>Removes devices from a group, by hostname.</summary>
    /// <param name="groupId">The group's id.</param>
    /// <param name="hostnames">The devices.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    public virtual Task RemoveMembersAsync(string groupId, IReadOnlyList<string> hostnames, CancellationToken cancellationToken = default) =>
        Members(HttpMethod.Delete, groupId, hostnames, cancellationToken);

    private Task Members(HttpMethod method, string groupId, IReadOnlyList<string> hostnames, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(groupId);
        ArgumentNullException.ThrowIfNull(hostnames);
        NetBrainRequest request = new NetBrainRequest(method, "/V1/CMDB/DeviceGroups/{deviceGroupID}/devices").Route("deviceGroupID", groupId)
            .Body(new GroupMembersRequest(hostnames), NetBrainJsonContext.Default.GroupMembersRequest);
        return Transport.SendAsync(request, cancellationToken);
    }
}
