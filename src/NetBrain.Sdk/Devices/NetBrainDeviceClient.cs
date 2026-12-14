// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Devices;

/// <summary>
/// One device, named by its hostname: what <see cref="NetBrainDevicesClient"/>'s indexer answers, without a call
/// (ADR 0009 §6). Each method is the devices client's method for this hostname.
/// </summary>
/// <example>
/// <code>
/// NetBrainDeviceClient core = netbrain.Devices["core1"];
/// NetBrainDevice? device = await core.FindAsync();
/// NetBrainDeviceConfiguration configuration = await core.GetConfigurationAsync();
/// </code>
/// </example>
public class NetBrainDeviceClient
{
    private readonly NetBrainDevicesClient? _devices;

    /// <summary>Initializes a handle for a mock, which overrides the members it uses.</summary>
    protected NetBrainDeviceClient()
    {
        Hostname = string.Empty;
    }

    internal NetBrainDeviceClient(NetBrainDevicesClient devices, string hostname)
    {
        _devices = devices;
        Hostname = hostname;
    }

    /// <summary>Gets the device's hostname.</summary>
    public virtual string Hostname { get; }

    private NetBrainDevicesClient Devices =>
        _devices ?? throw new InvalidOperationException("This handle was made for a mock; override the members the test uses.");

    /// <summary>Answers the device with all its attributes.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The device.</returns>
    /// <exception cref="NetBrainNotFoundException">NetBrain lists no device with this hostname.</exception>
    public virtual Task<NetBrainDevice> GetAsync(CancellationToken cancellationToken = default) => Devices.GetAsync(Hostname, cancellationToken);

    /// <summary>Answers the device with all its attributes, or <see langword="null"/> when NetBrain lists none with this hostname.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The device, or <see langword="null"/>.</returns>
    public virtual Task<NetBrainDevice?> FindAsync(CancellationToken cancellationToken = default) => Devices.FindAsync(Hostname, cancellationToken);

    /// <summary>Answers the device's attributes (<c>GET /V1/CMDB/Devices/Attributes</c>).</summary>
    /// <param name="attributeName">One attribute, or <see langword="null"/> for all of them.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The attributes.</returns>
    public virtual Task<NetBrainDeviceAttributes> GetAttributesAsync(string? attributeName = null, CancellationToken cancellationToken = default) =>
        Devices.GetAttributesAsync(Hostname, attributeName, cancellationToken);

    /// <summary>Sets one of the device's attributes (<c>PUT /V1/CMDB/Devices/Attributes</c>).</summary>
    /// <param name="attributeName">The attribute.</param>
    /// <param name="value">The value.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes when NetBrain has set it.</returns>
    public virtual Task SetAttributeAsync(string attributeName, string value, CancellationToken cancellationToken = default) =>
        Devices.SetAttributeAsync(Hostname, attributeName, value, cancellationToken);

    /// <summary>Answers the device's configuration as NetBrain last retrieved it.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The configuration.</returns>
    public virtual Task<NetBrainDeviceConfiguration> GetConfigurationAsync(CancellationToken cancellationToken = default) =>
        Devices.GetConfigurationAsync(Hostname, cancellationToken);

    /// <summary>Answers current-baseline data of the device.</summary>
    /// <param name="kind">What to read.</param>
    /// <param name="tableName">The table, for <see cref="NetBrainDeviceDataKind.DataTable"/>.</param>
    /// <param name="command">The CLI command, for <see cref="NetBrainDeviceDataKind.CommandOutput"/>.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The data.</returns>
    public virtual Task<NetBrainDeviceData> GetDataAsync(NetBrainDeviceDataKind kind, string? tableName = null, string? command = null, CancellationToken cancellationToken = default) =>
        Devices.GetDataAsync(new NetBrainDeviceDataQuery { Kind = kind, Hostname = Hostname, TableName = tableName, Command = command }, cancellationToken);

    /// <summary>Answers the front server that reaches the device.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The front server.</returns>
    public virtual Task<NetBrainDeviceFrontServer> GetFrontServerAsync(CancellationToken cancellationToken = default) =>
        Devices.GetFrontServerAsync(Hostname, cancellationToken);

    /// <summary>Deletes the device from NetBrain's inventory.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes when NetBrain has deleted it.</returns>
    public virtual Task DeleteAsync(CancellationToken cancellationToken = default) => Devices.DeleteAsync(null, [Hostname], cancellationToken);

    /// <summary>Answers the hostname.</summary>
    /// <returns>The hostname.</returns>
    public override string ToString() => Hostname;
}
