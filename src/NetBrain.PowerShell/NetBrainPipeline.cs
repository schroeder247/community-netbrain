// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using System.Threading.Channels;

namespace Community.NetBrain.PowerShell;

/// <summary>
/// What one running command writes: output and log records produced on whatever thread the SDK continues on, queued
/// here and written by the command on its own pipeline thread (PowerShell accepts writes from that thread only). At most
/// <see cref="Room"/> output objects wait at once, so a slow command downstream paces the SDK's paging instead of the
/// whole result piling up in memory; log records never wait.
/// </summary>
internal sealed class NetBrainPipeline
{
    /// <summary>How many output objects may wait to be written: one page of NetBrain's largest.</summary>
    public const int Room = 100;

    // One token per output object waiting: a bounded channel, so writing a token waits while the pipeline is full.
    private readonly Channel<byte> _room = Channel.CreateBounded<byte>(new BoundedChannelOptions(Room) { SingleReader = true, FullMode = BoundedChannelFullMode.Wait });
    private static readonly AsyncLocal<NetBrainPipeline?> s_current = new();
    private readonly Channel<Action<Cmdlet>> _writes = Channel.CreateUnbounded<Action<Cmdlet>>(new UnboundedChannelOptions { SingleReader = true });

    /// <summary>Gets the pipeline of the command whose work is running on this flow, for the log bridge.</summary>
    public static NetBrainPipeline? Current => s_current.Value;

    public ChannelReader<Action<Cmdlet>> Reader => _writes.Reader;

    public static IDisposable Enter(NetBrainPipeline pipeline)
    {
        NetBrainPipeline? previous = s_current.Value;
        s_current.Value = pipeline;
        return new Exit(previous);
    }

    public void Post(Action<Cmdlet> write) => _ = _writes.Writer.TryWrite(write);

    /// <summary>Queues an output object once there is room, so the producer waits for the pipeline instead of racing ahead of it.</summary>
    public async ValueTask PostOutputAsync(object? item, CancellationToken cancellationToken)
    {
        await _room.Writer.WriteAsync(0, cancellationToken).ConfigureAwait(false);
        if (!_writes.Writer.TryWrite(cmdlet =>
            {
                _ = _room.Reader.TryRead(out _);
                cmdlet.WriteObject(item);
            }))
        {
            _ = _room.Reader.TryRead(out _);
        }
    }

    public void Complete() => _ = _writes.Writer.TryComplete();

    private sealed class Exit(NetBrainPipeline? previous) : IDisposable
    {
        public void Dispose() => s_current.Value = previous;
    }
}
