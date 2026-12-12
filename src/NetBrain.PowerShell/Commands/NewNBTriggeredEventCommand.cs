// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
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
        string json = Ticket switch
        {
            string text => text,
            PSObject { BaseObject: string text } => text,
            var value => NetBrainPowerShellJson.ToJson(value),
        };
        JsonElement ticket;
        try
        {
            using JsonDocument document = JsonDocument.Parse(json);
            ticket = document.RootElement.Clone();
        }
        catch (JsonException e)
        {
            WriteError(new ErrorRecord(new PSArgumentException("-Ticket is not JSON: " + e.Message, e), "TicketNotJson", ErrorCategory.InvalidArgument, Ticket));
            return;
        }
        if (ticket.ValueKind != JsonValueKind.Object)
        {
            WriteError(new ErrorRecord(new PSArgumentException("-Ticket must be one object, not " + ticket.ValueKind + "."), "TicketNotObject", ErrorCategory.InvalidArgument, Ticket));
            return;
        }
        if (ShouldProcess("NetBrain", "Send a ticket as an event"))
        {
            _ = TryWrite(ct => Service.TriggeredEvents.CreateAsync(ticket, ct));
        }
    }
}
