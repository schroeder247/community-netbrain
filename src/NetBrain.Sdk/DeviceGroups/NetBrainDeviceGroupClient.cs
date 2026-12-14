// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.DeviceGroups;

/// <summary>
/// One device group, named by its id: what <see cref="NetBrainDeviceGroupsClient"/>'s indexer answers, without a call
/// (ADR 0009 §6). Each method is the device groups client's method for this group.
/// </summary>
/// <example>
/// <code>
/// string id = await netbrain.DeviceGroups.CreateAsync("Shared Device Groups/Core");
/// NetBrainDeviceGroupClient core = netbrain.DeviceGroups[id];
/// await core.AddMembersAsync(["core1", "core2"]);
/// </code>
/// </example>
public class NetBrainDeviceGroupClient
{
    private readonly NetBrainDeviceGroupsClient? _groups;

    /// <summary>Initializes a handle for a mock, which overrides the members it uses.</summary>
    protected NetBrainDeviceGroupClient()
    {
        Id = string.Empty;
    }

    internal NetBrainDeviceGroupClient(NetBrainDeviceGroupsClient groups, string id)
    {
        _groups = groups;
        Id = id;
    }

    /// <summary>Gets the group's id.</summary>
    public virtual string Id { get; }

    private NetBrainDeviceGroupsClient Groups =>
        _groups ?? throw new InvalidOperationException("This handle was made for a mock; override the members the test uses.");

    /// <summary>Answers the group, from the groups NetBrain lists.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The group.</returns>
    /// <exception cref="NetBrainNotFoundException">NetBrain lists no group the user can see with this id.</exception>
    public virtual Task<NetBrainDeviceGroup> GetAsync(CancellationToken cancellationToken = default) => Groups.GetAsync(Id, cancellationToken);

    /// <summary>Answers the group, from the groups NetBrain lists, or <see langword="null"/> when it lists none the user can see with this id.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The group, or <see langword="null"/>.</returns>
    public virtual Task<NetBrainDeviceGroup?> FindAsync(CancellationToken cancellationToken = default) => Groups.FindAsync(Id, cancellationToken);

    /// <summary>Deletes the group.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes when NetBrain has deleted it.</returns>
    public virtual Task DeleteAsync(CancellationToken cancellationToken = default) => Groups.DeleteAsync(Id, cancellationToken);

    /// <summary>Answers the hostnames of the devices in the group.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The hostnames.</returns>
    public virtual Task<IReadOnlyList<string>> GetMembersAsync(CancellationToken cancellationToken = default) => Groups.GetMembersAsync(Id, cancellationToken);

    /// <summary>Adds devices to the group, by hostname.</summary>
    /// <param name="hostnames">The devices.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes when NetBrain has added them.</returns>
    public virtual Task AddMembersAsync(IReadOnlyList<string> hostnames, CancellationToken cancellationToken = default) => Groups.AddMembersAsync(Id, hostnames, cancellationToken);

    /// <summary>Removes devices from the group, by hostname.</summary>
    /// <param name="hostnames">The devices.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes when NetBrain has removed them.</returns>
    public virtual Task RemoveMembersAsync(IReadOnlyList<string> hostnames, CancellationToken cancellationToken = default) => Groups.RemoveMembersAsync(Id, hostnames, cancellationToken);

    /// <summary>Answers the group's id.</summary>
    /// <returns>The id.</returns>
    public override string ToString() => Id;
}
