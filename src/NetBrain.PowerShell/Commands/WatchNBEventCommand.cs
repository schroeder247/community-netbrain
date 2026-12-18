// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Events;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Follows Event Console live: writes each event as it appears, and again when its count, acknowledgement or state changes (8.0 and later).</para>
/// <para type="description">Runs until Ctrl+C, or until a command downstream such as Select-Object -First has enough. Only what happens after it starts is written, unless -Since asks for what is already there first. Each event carries its Level. NetBrain has no push channel, so this polls, every 30 seconds by default.</para>
/// </summary>
[Cmdlet(VerbsCommon.Watch, "NBEvent")]
[OutputType(typeof(NetBrainEvent))]
public sealed class WatchNBEventCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">Whose events: Mine, Shared, Global; all three when left out.</para></summary>
    [Parameter]
    [ValidateSet("Mine", "Shared", "Global")]
    public NetBrainEventScope[]? Scope { get; set; }

    /// <summary><para type="description">Which levels: Information, Warning, Error; all three when left out.</para></summary>
    [Parameter]
    public NetBrainEventLevel[]? Level { get; set; }

    /// <summary><para type="description">Writes the events since this time first. Times without a zone are local.</para></summary>
    [Parameter]
    public DateTime? Since { get; set; }

    /// <summary><para type="description">Seconds between polls.</para></summary>
    [Parameter]
    [ValidateRange(1, 3600)]
    public int PollIntervalSec { get; set; } = 30;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        NetBrainEventQuery query = new() { Scopes = Scope ?? [], Levels = Level ?? [] };
        NetBrainWatchOptions options = NetBrainWatch.Options(PollIntervalSec, Since);
        NetBrainEventConsoleClient console = Service.EventConsole;
        _ = TryStream(ct => console.WatchAsync(query, options, ct));
    }
}
