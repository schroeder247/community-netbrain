// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Events;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets how NetBrain handled an event a third-party system sent it: whether it matched an event template, and the state of the task it started (8.02 and later).</para>
/// <para type="description">Names the event by the id New-NBTriggeredEvent wrote, or takes it through the pipeline.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBTriggeredEvent")]
[OutputType(typeof(NetBrainTriggeredEvent))]
public sealed class GetNBTriggeredEventCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The event's id.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true)]
    public string EventId { get; set; } = string.Empty;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        string eventId = EventId;
        _ = TryWrite(ct => Service.TriggeredEvents.GetAsync(eventId, ct), eventId);
    }
}
