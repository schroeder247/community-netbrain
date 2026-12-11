// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using System.Threading.Channels;

namespace Community.NetBrain.PowerShell;

/// <summary>
/// What one running command writes: output and log records produced on whatever thread the SDK continues on, queued
/// here and written by the command on its own pipeline thread (PowerShell accepts writes from that thread only).
/// </summary>
internal sealed class NetBrainPipeline
{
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

    public void Complete() => _ = _writes.Writer.TryComplete();

    private sealed class Exit(NetBrainPipeline? previous) : IDisposable
    {
        public void Dispose() => s_current.Value = previous;
    }
}
