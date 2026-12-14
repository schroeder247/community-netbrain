// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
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

    /// <summary>Gets a handle on the device group <paramref name="groupId"/>; no call is made until one of its methods is.</summary>
    /// <param name="groupId">The group's id.</param>
    /// <returns>The handle.</returns>
    public virtual NetBrainDeviceGroupClient this[string groupId]
    {
        get
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(groupId);
            return new NetBrainDeviceGroupClient(this, groupId);
        }
    }

    /// <summary>Answers every device group the user can see.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The groups.</returns>
    public virtual Task<IReadOnlyList<NetBrainDeviceGroup>> GetAllAsync(CancellationToken cancellationToken = default) =>
        Transport.SendAsync(NetBrainRequest.Get("/V1/CMDB/DeviceGroups"), NetBrainJsonContext.Default.DeviceGroupsEnvelope,
            static reply => (IReadOnlyList<NetBrainDeviceGroup>)(reply.DeviceGroups ?? []), cancellationToken);

    /// <summary>Answers the device group <paramref name="groupId"/>, from <see cref="GetAllAsync"/>.</summary>
    /// <param name="groupId">The group's id.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The group.</returns>
    /// <exception cref="NetBrainNotFoundException">NetBrain lists no group the user can see with that id.</exception>
    public virtual async Task<NetBrainDeviceGroup> GetAsync(string groupId, CancellationToken cancellationToken = default) =>
        await FindAsync(groupId, cancellationToken).ConfigureAwait(false)
        ?? throw new NetBrainNotFoundException("NetBrain lists no device group with the id '" + groupId + "'.");

    /// <summary>Answers the device group <paramref name="groupId"/>, from <see cref="GetAllAsync"/>, or <see langword="null"/> when NetBrain lists none the user can see.</summary>
    /// <param name="groupId">The group's id.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The group, or <see langword="null"/>.</returns>
    public virtual async Task<NetBrainDeviceGroup?> FindAsync(string groupId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(groupId);
        IReadOnlyList<NetBrainDeviceGroup> groups = await GetAllAsync(cancellationToken).ConfigureAwait(false);
        return groups.FirstOrDefault(g => string.Equals(g.Id, groupId, StringComparison.Ordinal));
    }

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
    public virtual Task<IReadOnlyList<string>> GetMembersAsync(string groupId, CancellationToken cancellationToken = default)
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
