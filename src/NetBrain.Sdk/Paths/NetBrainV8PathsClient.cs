// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Http;
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.Paths;

/// <summary>
/// The path calls of the 8.x family (7.1 to R10.0a): Calculate Path in the body these releases document, the gateway as
/// <c>sourceGwIP</c>, <c>sourceGwDev</c> and <c>sourceGwIntf</c> with a <c>pathAnalysisSet</c>, where R10.1 and later take
/// the resolved gateway whole as <c>sourceGateway</c>.
/// </summary>
/// <remarks>
/// R10.1 redesigned the body (docs/upstream-defects.md, NB-API-015), but from V8.0 to R10.0a NetBrain documents both:
/// its Calculate Path page the flat one (V8.03/Path Management/Calculate Path API.md:29), its step-by-step Path
/// Calculation page the <c>sourceGateway</c> one (V8.03/Path Management/Path Calculation API.md:182), each with a
/// matching Resolve Gateway reply (Resolve Device Gateway API.md:58 against Path Calculation API.md:61). So the body
/// follows the gateway: one the server resolved as <c>ip</c>, <c>devName</c> and <c>intfName</c> is sent flat; one it
/// resolved as <c>gatewayName</c>, <c>type</c> and <c>payload</c> is sent as <c>sourceGateway</c>.
/// </remarks>
public class NetBrainV8PathsClient : NetBrainPathsClient
{
    /// <summary>Initializes a client for a mock, which overrides the members it uses.</summary>
    protected NetBrainV8PathsClient()
    {
    }

    internal NetBrainV8PathsClient(NetBrainTransport transport)
        : base(transport)
    {
    }

    /// <inheritdoc/>
    /// <exception cref="NetBrainVersionException">
    /// A gateway in the flat form comes with <see cref="NetBrainPathRequest.Options"/>, a routing scheme or a group, which
    /// that body does not have.
    /// </exception>
    /// <remarks>
    /// The flat body's <c>isLive</c> is sent as 0 or 1, as its table and its cURL example write it (V8.03/Path
    /// Management/Calculate Path API.md:36 and :157; its Python example sends a Boolean, :107); its
    /// <c>pathAnalysisSet</c> is <see cref="NetBrainPathType.L3"/> unless the request sets one.
    /// </remarks>
    public override async Task<string> StartAsync(NetBrainPathRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        NetBrainPathRequest resolved = await WithGatewayAsync(request, cancellationToken).ConfigureAwait(false);
        bool flat = resolved.SourceGateway!.HasFlatForm;
        NetBrainRequest call = flat ? FlatCall(resolved) : SourceGatewayCall(resolved);
        NetBrainLog.PathBodyForm(Transport.Logger, flat ? "sourceGwIP" : "sourceGateway");
        return await SendStartAsync(call, cancellationToken).ConfigureAwait(false);
    }

    private static NetBrainRequest FlatCall(NetBrainPathRequest request)
    {
        CheckPort(request.SourcePort, nameof(request.SourcePort));
        CheckPort(request.DestinationPort, nameof(request.DestinationPort));
        if (request.Options is not null || request.RoutingScheme is not null || request.Group is not null)
        {
            throw new NetBrainVersionException("The server resolved this gateway in the NetBrain 7.x and 8.x form, whose Calculate Path body has no "
                + "advanced options, routing scheme or group; leave them out, or use PathType.");
        }
        if (request.PathType is NetBrainPathType.None) throw new ArgumentException("PathType None is not a path type NetBrain takes.", nameof(request));
        NetBrainPathGateway gateway = request.SourceGateway!;
        return NetBrainRequest.Post(CalculationPath).Body(
            new CalculatePathV8Request(request.Source.ToString(), request.SourcePort, gateway.Ip!.ToString(), gateway.DeviceName!, gateway.InterfaceName!,
                request.Destination.ToString(), request.DestinationPort, (int)(request.PathType ?? NetBrainPathType.L3), (int)request.Protocol, request.Live ? 1 : 0),
            PathsJsonContext.Default.CalculatePathV8Request);
    }
}
