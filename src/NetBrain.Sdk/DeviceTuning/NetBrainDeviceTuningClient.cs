// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Globalization;
using Community.NetBrain.Http;
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.DeviceTuning;

/// <summary>
/// Tunes devices' access (Tune Devices Access): has NetBrain try reaching devices by ping, SNMP, CLI login and enable
/// mode with the network settings it has, and answers how each went. Every family takes the same calls.
/// </summary>
public class NetBrainDeviceTuningClient
{
    private const string TunePath = "/V1/CMDB/TuneDevices";

    /// <summary>The devices a result page asks for, when no hostnames are named.</summary>
    private const int Page = 100;

    private readonly NetBrainTransport? _transport;

    /// <summary>Initializes a client for a mock, which overrides the members it uses.</summary>
    protected NetBrainDeviceTuningClient()
    {
    }

    internal NetBrainDeviceTuningClient(NetBrainTransport transport) => _transport = transport;

    private protected NetBrainTransport Transport =>
        _transport ?? throw new InvalidOperationException("This client was made for a mock; override the members the test uses.");

    /// <summary>Starts a tune task (<c>POST /V1/CMDB/TuneDevices</c>); follow it with <see cref="GetResultAsync"/> or use <see cref="RunAndWaitAsync"/>.</summary>
    /// <param name="request">Which devices and checks; every device and NetBrain's default checks when <see langword="null"/>.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The new task's id.</returns>
    /// <remarks>
    /// The checks are sent as <c>isCheckPing</c> and so on, as the examples write them (the table capitalizes them), and as
    /// JSON Booleans, as the table types them (the cURL example sends strings) (docs/upstream-defects.md, NB-API-070).
    /// </remarks>
    public virtual Task<string> StartAsync(NetBrainTuneRequest? request = null, CancellationToken cancellationToken = default)
    {
        request ??= new NetBrainTuneRequest();
        TuneRequest body = new(request.CheckPing, request.CheckSnmp, request.CheckCliLogin, request.CheckCliEnable, request.Hostnames);
        return Transport.SendAsync(NetBrainRequest.Post(TunePath).Body(body, DeviceTuningJsonContext.Default.TuneRequest), DeviceTuningJsonContext.Default.TuneStartEnvelope,
            static reply => reply.TaskId ?? throw new InvalidDataException("NetBrain started a tune task but answered no task id."), cancellationToken);
    }

    /// <summary>Answers a tune task's state and its results so far (<c>GET /V1/CMDB/TuneDevices</c>).</summary>
    /// <param name="taskId">The id <see cref="StartAsync"/> answered.</param>
    /// <param name="hostnames">Only these devices' results; every device's, read 100 at a time, when <see langword="null"/>.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The state and results.</returns>
    public virtual async Task<NetBrainTuneResult> GetResultAsync(string taskId, IReadOnlyList<string>? hostnames = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(taskId);
        if (hostnames is { Count: > 0 })
        {
            TuneResultEnvelope named = await Transport.SendAsync(NetBrainRequest.Get(TunePath).Query("taskId", taskId).Query("hostnames", hostnames),
                DeviceTuningJsonContext.Default.TuneResultEnvelope, static r => r, cancellationToken).ConfigureAwait(false);
            return named.ToResult(taskId, named.Devices ?? []);
        }
        // The result is one state over every device, so the pages are gathered rather than streamed.
        List<TuneDeviceWire> devices = [];
        TuneResultEnvelope reply;
        string? previousFirst = null;
        for (int begin = 0; ; begin += Page)
        {
            reply = await Transport.SendAsync(NetBrainRequest.Get(TunePath).Query("taskId", taskId).Query("begin", begin).Query("count", Page),
                DeviceTuningJsonContext.Default.TuneResultEnvelope, static r => r, cancellationToken).ConfigureAwait(false);
            List<TuneDeviceWire> page = reply.Devices ?? [];
            // A server that ignores begin answers the first page again: stop there, as the other pagers do.
            if (page.Count == 0 || (previousFirst is not null && string.Equals(page[0].DeviceName, previousFirst, StringComparison.Ordinal))) break;
            devices.AddRange(page);
            if (page.Count < Page) break;
            previousFirst = page[0].DeviceName;
        }
        return reply.ToResult(taskId, devices);
    }

    /// <summary>Starts a tune task, waits for it to stop and answers every device's result.</summary>
    /// <param name="request">Which devices and checks; every device and NetBrain's default checks when <see langword="null"/>.</param>
    /// <param name="pollInterval">How often to ask for the state; 5 seconds when <see langword="null"/>.</param>
    /// <param name="timeout">How long to wait in all; 1 hour when <see langword="null"/>.</param>
    /// <param name="cancellationToken">Cancels the wait (the task goes on on the server).</param>
    /// <returns>The results.</returns>
    /// <exception cref="NetBrainApiException">NetBrain answered the task as invalid.</exception>
    /// <exception cref="TimeoutException">The task had not stopped within <paramref name="timeout"/>.</exception>
    public virtual async Task<NetBrainTuneResult> RunAndWaitAsync(NetBrainTuneRequest? request = null, TimeSpan? pollInterval = null, TimeSpan? timeout = null, CancellationToken cancellationToken = default)
    {
        TimeSpan interval = pollInterval ?? TimeSpan.FromSeconds(5);
        TimeSpan limit = timeout ?? TimeSpan.FromHours(1);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(interval, TimeSpan.Zero, nameof(pollInterval));
        TimeProvider time = Transport.Time;
        string taskId = await StartAsync(request, cancellationToken).ConfigureAwait(false);
        using NetBrainPoll poll = new(interval, limit, time);
        while (true)
        {
            TuneResultEnvelope state = await Transport.SendAsync(NetBrainRequest.Get(TunePath).Query("taskId", taskId).Query("begin", 0).Query("count", 1),
                DeviceTuningJsonContext.Default.TuneResultEnvelope, static r => r, cancellationToken).ConfigureAwait(false);
            NetBrainTuneTaskStatus status = state.Status ?? NetBrainTuneTaskStatus.Invalid;
            NetBrainLog.TunePolled(Transport.Logger, taskId, status.ToString());
            switch (status)
            {
                case NetBrainTuneTaskStatus.Stopped:
                    return await GetResultAsync(taskId, request?.Hostnames, cancellationToken).ConfigureAwait(false);
                case NetBrainTuneTaskStatus.Invalid:
                    throw new NetBrainApiException(string.Create(CultureInfo.InvariantCulture, $"NetBrain answered tune task '{taskId}' as invalid."));
            }
            await poll.NextAsync(() => string.Create(CultureInfo.InvariantCulture, $"Tune task '{taskId}' was still {status} after {limit}."), cancellationToken).ConfigureAwait(false);
        }
    }
}
