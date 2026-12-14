// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Xunit;

namespace Community.NetBrain.PowerShell.Tests;

/// <summary>A slow command downstream paces the SDK's paging instead of the result piling up in memory.</summary>
public sealed class PipelineBackpressureTests
{
    [Fact]
    public async Task An_output_object_waits_once_a_page_of_them_is_queued_and_goes_once_one_is_written()
    {
        NetBrainPipeline pipeline = new();
        for (int i = 0; i < NetBrainPipeline.Room; i++) await pipeline.PostOutputAsync(i, TestContext.Current.CancellationToken);

        ValueTask waiting = pipeline.PostOutputAsync("one too many", TestContext.Current.CancellationToken);
        Assert.False(waiting.IsCompleted);
        pipeline.Post(_ => { });
        Assert.False(waiting.IsCompleted);

        Assert.True(pipeline.Reader.TryRead(out Action<Cmdlet>? first));
        // The write frees its room before it writes; a cmdlet without a runtime then refuses the write itself.
        Assert.Throws<NotImplementedException>(() => first(new Probe()));
        await waiting.AsTask().WaitAsync(TimeSpan.FromSeconds(5), TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task A_stopped_command_stops_waiting_for_room()
    {
        NetBrainPipeline pipeline = new();
        for (int i = 0; i < NetBrainPipeline.Room; i++) await pipeline.PostOutputAsync(i, TestContext.Current.CancellationToken);
        using CancellationTokenSource stop = new();

        ValueTask waiting = pipeline.PostOutputAsync("stopped", stop.Token);
        await stop.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => waiting.AsTask());
    }

    private sealed class Probe : Cmdlet
    {
    }
}
