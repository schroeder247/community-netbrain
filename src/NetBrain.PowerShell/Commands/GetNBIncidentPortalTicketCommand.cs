// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.TriggeredAutomation;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets a temporary Incident Portal access token, which opens an incident's portal without signing in (R10.1 and later).</para>
/// <para type="description">Names the portal record by id, or takes an incident's IncidentId through the pipeline. The token is a credential: the object's Ticket holds it, and its text form leaves it out.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBIncidentPortalTicket")]
[OutputType(typeof(NetBrainPortalTicket))]
public sealed class GetNBIncidentPortalTicketCommand : NetBrainTafCmdlet
{
    /// <summary><para type="description">The Incident Portal record's id, such as an incident id.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true)]
    [Alias("IncidentId")]
    public string PortalId { get; set; } = string.Empty;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (Taf("Get-NBIncidentPortalTicket") is not { } taf) return;
        string portalId = PortalId;
        _ = TryWrite(ct => taf.GetPortalTicketAsync(portalId, ct), portalId);
    }
}
