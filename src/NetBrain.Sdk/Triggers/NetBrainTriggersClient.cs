// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using Community.NetBrain.Http;
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.Triggers;

/// <summary>
/// Triggers diagnoses through NetBrain's API stubs (Trigger Diagnosis API): one call, <c>POST /V1/Triggers/Run</c>, whose
/// body NetBrain documents as a page per map mode; <see cref="NetBrainTriggerRequest"/> covers them as one request with
/// a <see cref="NetBrainTriggerMap"/> per mode (docs/upstream-defects.md, NB-API-016).
/// </summary>
public class NetBrainTriggersClient
{
    private const string RunPath = "/V1/Triggers/Run";
    private readonly NetBrainTransport? _transport;

    /// <summary>Initializes a client for a mock, which overrides the members it uses.</summary>
    protected NetBrainTriggersClient()
    {
    }

    internal NetBrainTriggersClient(NetBrainTransport transport) => _transport = transport;

    private protected NetBrainTransport Transport =>
        _transport ?? throw new InvalidOperationException("This client was made for a mock; override the members the test uses.");

    /// <summary>Triggers a diagnosis and answers the map it opened.</summary>
    /// <param name="request">The diagnosis.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The map.</returns>
    /// <exception cref="NetBrainApiException">NetBrain refused the run, with its status code or with its own error text.</exception>
    /// <remarks>
    /// NetBrain's table lists the usual <c>statusCode</c> (R13/Trigger Diagnosis API/Trigger Diagnosis API.md:389) but its
    /// examples answer without it (:399) and refuse with an <c>error</c> text instead (:560 on); a reply is read either
    /// way, and an <c>error</c> is thrown as a refusal.
    /// </remarks>
    public virtual async Task<NetBrainTriggerResult> RunAsync(NetBrainTriggerRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        NetBrainRequest call = NetBrainRequest.Post(RunPath).Body(TriggerRunRequest.From(request), PathsJsonContext.Default.TriggerRunRequest);
        JsonElement reply = await Transport.SendRawAsync(call, cancellationToken).ConfigureAwait(false);
        if (reply.ValueKind != JsonValueKind.Object) throw new InvalidDataException("NetBrain answered " + RunPath + " with no object.");
        if (reply.TryGetProperty("error", out JsonElement error) && error.ValueKind is not (JsonValueKind.Null or JsonValueKind.Undefined))
        {
            string text = error.ValueKind == JsonValueKind.String ? error.GetString() ?? string.Empty : error.GetRawText();
            NetBrainLog.TriggerRefused(Transport.Logger, "POST", RunPath, text);
            throw new NetBrainApiException("NetBrain refused POST " + RunPath + ": " + text, 0, text, 200, "POST", RunPath);
        }
        return reply.Deserialize(PathsJsonContext.Default.NetBrainTriggerResult) ?? throw new InvalidDataException("NetBrain answered " + RunPath + " with no map.");
    }
}
