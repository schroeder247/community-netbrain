// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Events;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets Event Console's events: the alerts Qapps, monitors, benchmarks and triggered diagnoses raise (8.0 and later).</para>
/// <para type="description">Every scope (Mine, Shared, Global) and level (Information, Warning, Error) at any time unless narrowed. Times without a zone are local. Pipe the events to Set-NBEvent or Remove-NBEvent.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBEvent")]
[OutputType(typeof(NetBrainEvent))]
public sealed class GetNBEventCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">Whose events: Mine, Shared, Global; all three when left out.</para></summary>
    [Parameter]
    [ValidateSet("Mine", "Shared", "Global")]
    public NetBrainEventScope[]? Scope { get; set; }

    /// <summary><para type="description">Which levels: Information, Warning, Error; all three when left out.</para></summary>
    [Parameter]
    public NetBrainEventLevel[]? Level { get; set; }

    /// <summary><para type="description">The earliest time of the events.</para></summary>
    [Parameter]
    public DateTime? Start { get; set; }

    /// <summary><para type="description">The latest time of the events.</para></summary>
    [Parameter]
    public DateTime? End { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        NetBrainEventQuery query = new() { Scopes = Scope ?? [], Levels = Level ?? [], Start = Moment(Start), End = Moment(End) };
        _ = TryWriteEach(ct => Service.EventConsole.GetEventsAsync(query, ct));
    }

    private static DateTimeOffset? Moment(DateTime? time) =>
        time is not { } t ? null : t.Kind == DateTimeKind.Unspecified ? new DateTimeOffset(DateTime.SpecifyKind(t, DateTimeKind.Local)) : new DateTimeOffset(t);
}
