// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.AuditLogs;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets NetBrain's audit log between two times: who did what, from where, in which module (8.03 and later).</para>
/// <para type="description">Writes entries as NetBrain answers them, 100 to a call; -Tenant and -Domain (by id or name) and -Module (such as Login) narrow them. Times without a zone are local. What the signed-in user may see depends on their privileges.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBAuditLog")]
[OutputType(typeof(NetBrainAuditLog))]
public sealed class GetNBAuditLogCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The earliest time.</para></summary>
    [Parameter(Mandatory = true, Position = 0)]
    public DateTime Start { get; set; }

    /// <summary><para type="description">The latest time.</para></summary>
    [Parameter(Mandatory = true, Position = 1)]
    public DateTime End { get; set; }

    /// <summary><para type="description">The tenant, by id or name.</para></summary>
    [Parameter]
    public string? Tenant { get; set; }

    /// <summary><para type="description">The domain, by id or name.</para></summary>
    [Parameter]
    public string? Domain { get; set; }

    /// <summary><para type="description">The modules, such as Login or Device Management.</para></summary>
    [Parameter]
    public string[]? Module { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        NetBrainAuditLogQuery query = new() { Start = Moment(Start), End = Moment(End), Tenant = Tenant, Domain = Domain, Modules = Module ?? [] };
        NetBrainAuditLogsClient logs = Service.AuditLogs;
        _ = TryStream(ct => logs.EnumerateAsync(query, ct));
    }

    private static DateTimeOffset Moment(DateTime time) =>
        time.Kind == DateTimeKind.Unspecified ? new DateTimeOffset(DateTime.SpecifyKind(time, DateTimeKind.Local)) : new DateTimeOffset(time);
}
