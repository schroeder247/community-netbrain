// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Discovery;

/// <summary>
/// One thing a discovery watch reports (<see cref="NetBrainDiscoveryClient.WatchAsync"/>): the task's state changed
/// (<see cref="NetBrainDiscoveryStatusChange"/>), a device's live access log gained a line (<see cref="NetBrainDiscoveryLogLine"/>),
/// or a run ended with a device (<see cref="NetBrainDiscoveryDeviceOutcome"/>). Switch on the type.
/// </summary>
public abstract record NetBrainDiscoveryUpdate
{
    private protected NetBrainDiscoveryUpdate(string task, DateTimeOffset time)
    {
        Task = task;
        Time = time;
    }

    /// <summary>Gets the task's id or name, as the watch was given it.</summary>
    public string Task { get; init; }

    /// <summary>Gets when the watch saw it, by the client's clock.</summary>
    public DateTimeOffset Time { get; init; }
}

/// <summary>The discovery task's state changed; the first poll always reports the state it finds.</summary>
/// <param name="Task">The task's id or name.</param>
/// <param name="Time">When the watch saw it.</param>
/// <param name="Status">The new state.</param>
public sealed record NetBrainDiscoveryStatusChange(string Task, DateTimeOffset Time, NetBrainDiscoveryTaskStatus Status) : NetBrainDiscoveryUpdate(Task, Time);

/// <summary>A device's live access log gained a line while the run went on.</summary>
/// <param name="Task">The task's id or name.</param>
/// <param name="Time">When the watch saw it.</param>
/// <param name="ManagementIp">The device's management address.</param>
/// <param name="Text">The line, without its line break.</param>
public sealed record NetBrainDiscoveryLogLine(string Task, DateTimeOffset Time, string ManagementIp, string Text) : NetBrainDiscoveryUpdate(Task, Time);

/// <summary>A run ended, and this is what it found at one address; <see cref="NetBrainDiscoveryResult.Failures"/> names any check that failed.</summary>
/// <param name="Task">The task's id or name.</param>
/// <param name="Time">When the watch saw it.</param>
/// <param name="Result">The device's result.</param>
public sealed record NetBrainDiscoveryDeviceOutcome(string Task, DateTimeOffset Time, NetBrainDiscoveryResult Result) : NetBrainDiscoveryUpdate(Task, Time);
