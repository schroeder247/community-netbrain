// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Diagnostics.CodeAnalysis;
using System.Management.Automation;
using System.Management.Automation.Runspaces;

namespace Community.NetBrain.PowerShell;

/// <summary>
/// The base of the module's commands: runs the SDK's asynchronous work on PowerShell's stop token (Ctrl+C), writes its
/// output and logs on the pipeline thread as they come, and turns a failure into one error record.
/// </summary>
public abstract class NetBrainCmdlet : PSCmdlet
{
    private protected NetBrainCmdlet()
    {
    }

    private protected static NetBrainContext Context => NetBrainContext.Of(Runspace.DefaultRunspace);

    /// <summary>Runs <paramref name="work"/>; on failure writes the error and answers <see langword="false"/>.</summary>
    private protected bool TryRun(Func<CancellationToken, Task> work, object? target = null) =>
        Run(async (_, ct) => await work(ct).ConfigureAwait(false), target);

    /// <summary>Runs <paramref name="work"/> and writes what it answers.</summary>
    private protected bool TryWrite<T>(Func<CancellationToken, Task<T>> work, object? target = null) =>
        Run(async (pipeline, ct) =>
        {
            T result = await work(ct).ConfigureAwait(false);
            pipeline.Post(cmdlet => cmdlet.WriteObject(result));
        }, target);

    /// <summary>Runs <paramref name="work"/> and writes each item of what it answers.</summary>
    private protected bool TryWriteEach<T>(Func<CancellationToken, Task<IReadOnlyList<T>>> work, Func<T, bool>? keep = null, object? target = null) =>
        Run(async (pipeline, ct) =>
        {
            foreach (T item in await work(ct).ConfigureAwait(false))
                if (keep is null || keep(item)) pipeline.Post(cmdlet => cmdlet.WriteObject(item));
        }, target);

    /// <summary>
    /// Writes a stream one object at a time as it arrives, the ones <paramref name="keep"/> keeps; reading stops when
    /// the pipeline stops.
    /// </summary>
    private protected bool TryStream<T>(Func<CancellationToken, IAsyncEnumerable<T>> source, object? target = null, Func<T, bool>? keep = null) =>
        Run(async (pipeline, ct) =>
        {
            await foreach (T item in source(ct).WithCancellation(ct).ConfigureAwait(false))
                if (keep is null || keep(item)) pipeline.Post(cmdlet => cmdlet.WriteObject(item));
        }, target);

    [SuppressMessage("ApiDesign", "RS0030:Do not use banned APIs", Justification = "A cmdlet's record methods are synchronous and must write on the pipeline thread: this drain is the one place the module blocks, on PowerShell's own stop token.")]
    private bool Run(Func<NetBrainPipeline, CancellationToken, Task> work, object? target)
    {
        NetBrainPipeline pipeline = new();
        // PowerShell cancels its stop token on Ctrl+C, but not when a command downstream (Select-Object -First) ends the
        // pipeline: then writing throws, and this token stops the work instead.
        using CancellationTokenSource cancel = CancellationTokenSource.CreateLinkedTokenSource(PipelineStopToken);
        CancellationToken stop = cancel.Token;
        Task running;
        using (NetBrainPipeline.Enter(pipeline))
        {
            running = RunAndCompleteAsync(work, pipeline, stop);
        }
        try
        {
            while (pipeline.Reader.WaitToReadAsync(stop).AsTask().GetAwaiter().GetResult())
            {
                while (pipeline.Reader.TryRead(out Action<Cmdlet>? write)) write(this);
            }
            running.GetAwaiter().GetResult();
            return true;
        }
        catch (OperationCanceledException) when (PipelineStopToken.IsCancellationRequested)
        {
            throw new PipelineStoppedException();
        }
        catch (Exception failure) when (NetBrainErrors.IsReportable(failure))
        {
            WriteError(NetBrainErrors.Record(failure, target));
            return false;
        }
        finally
        {
            // However the drain ended, the work ends with it: nothing reads NetBrain for output nobody takes, and a
            // -SessionPerCommand sign-out afterwards is not undone by a call still in flight.
            if (!running.IsCompleted)
            {
                cancel.Cancel();
                ((Task)running).ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing).GetAwaiter().GetResult();
            }
        }
    }

    private static async Task RunAndCompleteAsync(Func<NetBrainPipeline, CancellationToken, Task> work, NetBrainPipeline pipeline, CancellationToken stop)
    {
        try
        {
            await work(pipeline, stop).ConfigureAwait(false);
        }
        finally
        {
            pipeline.Complete();
        }
    }
}
