// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Http;
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.DataCenter;

/// <summary>
/// Operates a NetBrain deployment's data centers and front servers (Data Center Operation, R12 and later): a data
/// center's state, switching it, Front Servers and Front Server Controllers (R12.3 and later), and moving tenants between
/// controllers. A change NetBrain answers with <c>success: false</c> throws <see cref="NetBrainApiException"/>, as a refusal does.
/// </summary>
public class NetBrainDataCenterClient
{
    private readonly NetBrainTransport? _transport;

    /// <summary>Initializes a client for a mock, which overrides the members it uses.</summary>
    protected NetBrainDataCenterClient()
    {
    }

    internal NetBrainDataCenterClient(NetBrainTransport transport) => _transport = transport;

    private protected NetBrainTransport Transport =>
        _transport ?? throw new InvalidOperationException("This client was made for a mock; override the members the test uses.");

    /// <summary>Answers the state of the data center this client's server belongs to (<c>GET /V1/data-center/status</c>, R12.3 and later).</summary>
    /// <param name="timeout">How long NetBrain may take to tell, sent in whole seconds; its default (30 seconds) when <see langword="null"/>.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>
    /// The state: a number NetBrain's page does not list reads as its value (check it with <see cref="Enum.IsDefined{TEnum}(TEnum)"/>),
    /// and a reply without one as <see cref="NetBrainDataCenterStatus.Error"/>.
    /// </returns>
    public virtual Task<NetBrainDataCenterStatus> GetStatusAsync(TimeSpan? timeout = null, CancellationToken cancellationToken = default)
    {
        if (timeout is { } t) ArgumentOutOfRangeException.ThrowIfLessThan(t, TimeSpan.FromSeconds(1), nameof(timeout));
        return Transport.SendAsync(NetBrainRequest.Get("/V1/data-center/status").Query("timeout", Seconds(timeout)), DataCenterJsonContext.Default.DataCenterStatusEnvelope,
            static reply => (NetBrainDataCenterStatus)(reply.Status ?? (int)NetBrainDataCenterStatus.Error), cancellationToken);
    }

    /// <summary>Activates the data center this client's server belongs to (<c>POST /V1/data-center/opr</c>, operation 1).</summary>
    /// <param name="timeout">How long the switch may take; at least a second.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes once NetBrain has activated it.</returns>
    /// <exception cref="NetBrainApiException">NetBrain refused it, or answered <c>success: false</c>.</exception>
    /// <remarks>Deactivate the active data center through its own web API server first, then activate the backup through the backup's.</remarks>
    public virtual Task ActivateAsync(TimeSpan timeout, CancellationToken cancellationToken = default) => SwitchAsync(1, timeout, cancellationToken);

    /// <summary>Deactivates the data center this client's server belongs to (<c>POST /V1/data-center/opr</c>, operation 0).</summary>
    /// <param name="timeout">How long the switch may take; at least a second.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes once NetBrain has deactivated it.</returns>
    /// <exception cref="NetBrainApiException">NetBrain refused it, or answered <c>success: false</c>.</exception>
    public virtual Task DeactivateAsync(TimeSpan timeout, CancellationToken cancellationToken = default) => SwitchAsync(0, timeout, cancellationToken);

    private Task SwitchAsync(int operation, TimeSpan timeout, CancellationToken cancellationToken)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(timeout, TimeSpan.FromSeconds(1), nameof(timeout));
        return SuccessAsync(NetBrainRequest.Post("/V1/data-center/opr").Body(new DataCenterSwitchRequest(operation, Seconds(timeout)!.Value), DataCenterJsonContext.Default.DataCenterSwitchRequest), cancellationToken);
    }

    /// <summary>Lists the Front Servers, registered and connected or not (<c>GET /V1/CMDB/fs/list</c>, R12.3 and later); NetBrain may take a while.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The Front Servers.</returns>
    public virtual Task<IReadOnlyList<NetBrainFrontServer>> GetFrontServersAsync(CancellationToken cancellationToken = default) =>
        Transport.SendAsync(NetBrainRequest.Get("/V1/CMDB/fs/list"), DataCenterJsonContext.Default.FrontServersEnvelope,
            static reply => (IReadOnlyList<NetBrainFrontServer>)(reply.Items ?? []), cancellationToken);

    /// <summary>Lists the Front Server Controllers and whether each is connected (<c>GET /V1/CMDB/fsc/list</c>, R12.3 and later); NetBrain may take a while.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The controllers.</returns>
    /// <remarks>Their tenants are read from <c>tenants</c>, as the examples answer them, or the table's <c>tenantInfo</c> (docs/upstream-defects.md, NB-API-083).</remarks>
    public virtual Task<IReadOnlyList<NetBrainFrontServerController>> GetFrontServerControllersAsync(CancellationToken cancellationToken = default) =>
        Transport.SendAsync(NetBrainRequest.Get("/V1/CMDB/fsc/list"), DataCenterJsonContext.Default.FrontServerControllersEnvelope,
            static reply => (IReadOnlyList<NetBrainFrontServerController>)[.. (reply.Items ?? []).Select(c => c.ToController())], cancellationToken);

    /// <summary>Moves tenants, and their Front Servers, to a Front Server Controller or group (<c>POST /V1/CMDB/fsc/migrate-tenants</c>).</summary>
    /// <param name="tenantNames">The tenants' names.</param>
    /// <param name="targetController">The controller or group to move them to.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes once NetBrain has moved them.</returns>
    /// <exception cref="NetBrainApiException">NetBrain refused it, or answered <c>success: false</c>.</exception>
    public virtual Task MigrateTenantsAsync(IEnumerable<string> tenantNames, string targetController, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(tenantNames);
        ArgumentException.ThrowIfNullOrWhiteSpace(targetController);
        List<string> names = [.. tenantNames.Distinct(StringComparer.Ordinal)];
        if (names.Count == 0) throw new ArgumentException("Name at least one tenant.", nameof(tenantNames));
        return SuccessAsync(NetBrainRequest.Post("/V1/CMDB/fsc/migrate-tenants").Body(new MigrateTenantsRequest(names, targetController), DataCenterJsonContext.Default.MigrateTenantsRequest), cancellationToken);
    }

    /// <summary>Moves every tenant of one Front Server Controller or group to another (<c>POST /V1/CMDB/fsc/transfer-tenants</c>).</summary>
    /// <param name="sourceController">The controller or group to move them from.</param>
    /// <param name="targetController">The controller or group to move them to.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes once NetBrain has moved them.</returns>
    /// <exception cref="NetBrainApiException">NetBrain refused it, or answered <c>success: false</c>.</exception>
    public virtual Task TransferTenantsAsync(string sourceController, string targetController, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sourceController);
        ArgumentException.ThrowIfNullOrWhiteSpace(targetController);
        return SuccessAsync(NetBrainRequest.Post("/V1/CMDB/fsc/transfer-tenants").Body(new TransferTenantsRequest(sourceController, targetController), DataCenterJsonContext.Default.TransferTenantsRequest), cancellationToken);
    }

    private async Task SuccessAsync(NetBrainRequest request, CancellationToken cancellationToken)
    {
        if (!await Transport.SendAsync(request, DataCenterJsonContext.Default.SuccessEnvelope, static reply => reply.Succeeded ?? true, cancellationToken).ConfigureAwait(false))
            throw NetBrainApiException.Unsuccessful(Transport.Logger, request);
    }

    private static int? Seconds(TimeSpan? timeout) => timeout is { } t ? NetBrainValues.WholeSeconds(t) : null;
}
