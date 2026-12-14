// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Net;
using Community.NetBrain.Http;
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.Paths;

/// <summary>
/// Calculates network paths (Path Management): resolve the source's gateway, start the calculation with it, then read
/// what it found. The calls here are the R10.1 and later form; <see cref="NetBrainV8PathsClient"/> overrides the one
/// whose body R10.1 redesigned, and <see cref="NetBrainR11PathsClient"/> adds the calculation's state, waiting for it,
/// and Path Browser.
/// </summary>
public class NetBrainPathsClient
{
    /// <summary>The Calculate Path endpoint.</summary>
    private protected const string CalculationPath = "/V1/CMDB/Path/Calculation";

    /// <summary>A calculation's endpoints, by its task id.</summary>
    private protected const string TaskPath = CalculationPath + "/{taskID}";

    private readonly NetBrainTransport? _transport;

    /// <summary>Initializes a client for a mock, which overrides the members it uses.</summary>
    protected NetBrainPathsClient()
    {
    }

    internal NetBrainPathsClient(NetBrainTransport transport) => _transport = transport;

    private protected NetBrainTransport Transport =>
        _transport ?? throw new InvalidOperationException("This client was made for a mock; override the members the test uses.");

    /// <summary>Answers the gateways NetBrain resolves for a path's source (<c>GET /V1/CMDB/Path/Gateways</c>).</summary>
    /// <param name="ipOrHost">The source's address or hostname; to choose a client's gateway, an unused address in the gateway's subnet.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The candidates; pass one unchanged in a <see cref="NetBrainPathRequest"/>.</returns>
    /// <exception cref="NetBrainApiException">NetBrain found no gateway (792040) or refused the call.</exception>
    public virtual Task<IReadOnlyList<NetBrainPathGateway>> ResolveGatewaysAsync(string ipOrHost, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(ipOrHost);
        return Transport.SendAsync(NetBrainRequest.Get("/V1/CMDB/Path/Gateways").Query("ipOrHost", ipOrHost), PathsJsonContext.Default.GatewaysEnvelope,
            static reply => (IReadOnlyList<NetBrainPathGateway>)(reply.GatewayList ?? []), cancellationToken);
    }

    /// <summary>Answers the gateways NetBrain resolves for a path's source address (<c>GET /V1/CMDB/Path/Gateways</c>).</summary>
    /// <param name="source">The source's address; to choose a client's gateway, an unused address in the gateway's subnet.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The candidates; pass one unchanged in a <see cref="NetBrainPathRequest"/>.</returns>
    /// <exception cref="NetBrainApiException">NetBrain found no gateway (792040) or refused the call.</exception>
    public virtual Task<IReadOnlyList<NetBrainPathGateway>> ResolveGatewaysAsync(IPAddress source, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(source);
        return ResolveGatewaysAsync(source.ToString(), cancellationToken);
    }

    /// <summary>
    /// Starts a path calculation and answers its task id at once (<c>POST /V1/CMDB/Path/Calculation</c>); follow it with
    /// <see cref="GetOverviewAsync"/>, or on R10.1 and later with <see cref="NetBrainR11PathsClient.RunAndWaitAsync(NetBrainPathRequest, TimeSpan?, TimeSpan?, CancellationToken)"/>.
    /// </summary>
    /// <param name="request">
    /// The path; its gateway as <see cref="ResolveGatewaysAsync(IPAddress, CancellationToken)"/> answered it, or none
    /// for the first gateway NetBrain resolves for the source.
    /// </param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The calculation's task id.</returns>
    /// <exception cref="NetBrainNotFoundException">No gateway was given and NetBrain resolves none for the source.</exception>
    /// <exception cref="ArgumentException">The gateway lacks the fields NetBrain resolves (<c>gatewayName</c>, <c>type</c>, <c>payload</c>).</exception>
    /// <exception cref="NetBrainVersionException">The request sets <see cref="NetBrainPathRequest.PathType"/>, which only the 7.x and 8.x body has.</exception>
    /// <remarks>
    /// NetBrain accepts an empty or hand-built gateway, answers a task id and then fails the calculation (R13's page,
    /// docs/upstream-defects.md NB-API-033), so an incomplete gateway is refused here before anything is sent; and a task
    /// id alone is no success until the calculation's state says so.
    /// </remarks>
    public virtual async Task<string> StartAsync(NetBrainPathRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        NetBrainPathRequest resolved = await WithGatewayAsync(request, cancellationToken).ConfigureAwait(false);
        return await SendStartAsync(SourceGatewayCall(resolved), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Starts a path calculation from <paramref name="source"/>, through the first gateway NetBrain resolves for it, to
    /// <paramref name="destination"/>, and answers its task id at once.
    /// </summary>
    /// <param name="source">The source address.</param>
    /// <param name="destination">The destination address.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The calculation's task id.</returns>
    /// <exception cref="NetBrainNotFoundException">NetBrain resolves no gateway for the source.</exception>
    public virtual Task<string> StartAsync(IPAddress source, IPAddress destination, CancellationToken cancellationToken = default) =>
        StartAsync(new NetBrainPathRequest { Source = source, Destination = destination }, cancellationToken);

    /// <summary>Answers the hops of a finished calculation (<c>GET /V1/CMDB/Path/Calculation/{taskID}/Result</c>).</summary>
    /// <param name="taskId">The calculation's task id.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The hops, linked into a graph by <see cref="NetBrainPathHop.NextHopIds"/>.</returns>
    /// <exception cref="NetBrainApiException">The calculation has not finished or failed (794008), or the task is unknown (794004).</exception>
    public virtual Task<IReadOnlyList<NetBrainPathHop>> GetResultAsync(string taskId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(taskId);
        return Transport.SendAsync(NetBrainRequest.Get(TaskPath + "/Result").Route("taskID", taskId), PathsJsonContext.Default.PathResultEnvelope,
            static reply => (IReadOnlyList<NetBrainPathHop>)(reply.HopList ?? []), cancellationToken);
    }

    /// <summary>
    /// Answers what a finished calculation found, path by path and branch by branch, with why a branch failed
    /// (<c>GET /V1/CMDB/Path/Calculation/{taskID}/OverView</c>); NetBrain recommends it over <see cref="GetResultAsync"/>.
    /// </summary>
    /// <param name="taskId">The calculation's task id.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The overview.</returns>
    /// <remarks>
    /// The R12.3 and R13 pages show the reply wrapped in a JSON array (R13/Path Management/Get Path Calculation Overview
    /// API.md:84), while their own full example answers the object every other release shows (same page, :305); this
    /// reads the object.
    /// </remarks>
    public virtual Task<IReadOnlyList<NetBrainPathOverview>> GetOverviewAsync(string taskId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(taskId);
        return Transport.SendAsync(NetBrainRequest.Get(TaskPath + "/OverView").Route("taskID", taskId), PathsJsonContext.Default.PathOverviewEnvelope,
            static reply => (IReadOnlyList<NetBrainPathOverview>)(reply.PathOverview ?? []), cancellationToken);
    }

    /// <summary>Stops a running calculation (<c>POST /V1/CMDB/Path/Calculation/Stop</c>).</summary>
    /// <param name="taskId">The calculation's task id.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>Whether NetBrain stopped it.</returns>
    public virtual Task<bool> StopAsync(string taskId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(taskId);
        return Transport.SendAsync(NetBrainRequest.Post(CalculationPath + "/Stop").Query("taskId", taskId), PathsJsonContext.Default.PathStopEnvelope,
            static reply => reply.Result != false, cancellationToken);
    }

    /// <summary>Refuses a port outside 0–65535.</summary>
    internal static void CheckPort(int? port, string name)
    {
        if (port is < 0 or > 65535) throw new ArgumentOutOfRangeException(name, port, "A port is from 0 to 65535.");
    }

    /// <summary>
    /// Answers <paramref name="request"/> with its gateway: the one it names, or the first NetBrain resolves for its
    /// source, after refusing ports no gateway would make valid.
    /// </summary>
    private protected async Task<NetBrainPathRequest> WithGatewayAsync(NetBrainPathRequest request, CancellationToken cancellationToken)
    {
        CheckPort(request.SourcePort, nameof(request.SourcePort));
        CheckPort(request.DestinationPort, nameof(request.DestinationPort));
        if (request.SourceGateway is not null) return request;
        IReadOnlyList<NetBrainPathGateway> gateways = await ResolveGatewaysAsync(request.Source, cancellationToken).ConfigureAwait(false);
        if (gateways.Count == 0) throw new NetBrainNotFoundException("NetBrain resolves no gateway for " + request.Source + "; resolve one in its subnet and pass it.");
        NetBrainPathGateway first = gateways[0];
        NetBrainLog.PathGatewayChosen(Transport.Logger, first.GatewayName ?? first.DeviceName + "." + first.InterfaceName, gateways.Count, request.Source.ToString());
        return request with { SourceGateway = first };
    }

    /// <summary>Builds Calculate Path in its R10.1 form, after refusing what that form cannot carry.</summary>
    private protected static NetBrainRequest SourceGatewayCall(NetBrainPathRequest request)
    {
        CheckPort(request.SourcePort, nameof(request.SourcePort));
        CheckPort(request.DestinationPort, nameof(request.DestinationPort));
        if (request.PathType is not null)
        {
            throw new NetBrainVersionException("PathType (pathAnalysisSet) is only in the Calculate Path body of NetBrain 7.x and 8.x, which takes the "
                + "gateway as sourceGwIP, sourceGwDev and sourceGwIntf; the sourceGateway body has none. Set Options.L3ActivePath for the L3 active path.");
        }
        NetBrainPathGateway gateway = request.SourceGateway ?? throw new ArgumentException("The request has no gateway.", nameof(request));
        if (!gateway.HasSourceGatewayForm)
        {
            throw new ArgumentException(gateway.HasFlatForm
                ? "This gateway is in the NetBrain 7.x and 8.x form (ip, devName, intfName), which this server's Calculate Path does not take; resolve it on this server."
                : "The gateway lacks gatewayName, type or payload. Pass an entry of ResolveGatewaysAsync unchanged: NetBrain accepts an incomplete gateway "
                    + "and then fails the calculation (docs/upstream-defects.md, NB-API-033).", nameof(request));
        }
        return NetBrainRequest.Post(CalculationPath).Body(
            new CalculatePathRequest(request.Source.ToString(), request.SourcePort, gateway, request.Destination.ToString(), request.DestinationPort,
                (int)request.Protocol, request.Live, request.Options, (int?)request.RoutingScheme, request.Group),
            PathsJsonContext.Default.CalculatePathRequest);
    }

    /// <summary>Sends a Calculate Path call and answers the task id it starts.</summary>
    private protected async Task<string> SendStartAsync(NetBrainRequest call, CancellationToken cancellationToken)
    {
        string taskId = await Transport.SendAsync(call, PathsJsonContext.Default.PathTaskEnvelope,
            static reply => string.IsNullOrEmpty(reply.TaskId) ? throw new InvalidDataException("NetBrain accepted the path calculation but sent no task id.") : reply.TaskId,
            cancellationToken).ConfigureAwait(false);
        NetBrainLog.PathStarted(Transport.Logger, taskId);
        return taskId;
    }
}
