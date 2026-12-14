// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using System.Text.Json;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Sends a third-party ticket to NetBrain as an event, which NetBrain matches against its event templates to start a task (8.02 and later).</para>
/// <para type="description">-Ticket is the ticket's whole body: a hashtable, an object (from Invoke-RestMethod, say) or JSON text. Writes the event's id, for Get-NBTriggeredEvent.</para>
/// </summary>
[Cmdlet(VerbsCommon.New, "NBTriggeredEvent", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(string))]
public sealed class NewNBTriggeredEventCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The ticket's whole body: a hashtable, an object or JSON text.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipeline = true)]
    public object Ticket { get; set; } = null!;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        JsonElement ticket;
        try
        {
            ticket = NetBrainPowerShellJson.ToJsonObject(Ticket, nameof(Ticket));
        }
        catch (PSArgumentException e)
        {
            WriteError(new ErrorRecord(e, "TicketNotObject", ErrorCategory.InvalidArgument, Ticket));
            return;
        }
        if (ShouldProcess("NetBrain", "Send a ticket as an event"))
        {
            _ = TryWrite(ct => Service.TriggeredEvents.CreateAsync(ticket, ct));
        }
    }
}
