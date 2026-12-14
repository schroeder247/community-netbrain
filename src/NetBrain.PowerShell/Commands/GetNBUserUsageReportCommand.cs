// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Users;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets how NetBrain's users used it: a line per user, or with -UserName a line per session of one user.</para>
/// <para type="description">Every tenant, domain and time unless narrowed. NetBrain writes the times in US form without a zone, which are read as UTC, and the durations as 9h 40m 34s, which are read as TimeSpan values.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBUserUsageReport", DefaultParameterSetName = SummarySet)]
[OutputType(typeof(NetBrainUserUsage), typeof(NetBrainUserSession))]
public sealed class GetNBUserUsageReportCommand : NetBrainServerCmdlet
{
    private const string SummarySet = "Summary";
    private const string DetailSet = "Detail";

    /// <summary><para type="description">One user, whose sessions are listed one by one.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ParameterSetName = DetailSet, ValueFromPipelineByPropertyName = true)]
    [Alias("Name")]
    public string UserName { get; set; } = string.Empty;

    /// <summary><para type="description">The user's authentication server, when two servers have the name.</para></summary>
    [Parameter(ParameterSetName = DetailSet, ValueFromPipelineByPropertyName = true)]
    public string? AuthenticationServer { get; set; }

    /// <summary><para type="description">Only this tenant, by id.</para></summary>
    [Parameter]
    public string? TenantId { get; set; }

    /// <summary><para type="description">Only this domain, by id.</para></summary>
    [Parameter]
    public string? DomainId { get; set; }

    /// <summary><para type="description">The start of the period.</para></summary>
    [Parameter]
    [Alias("From", "StartTime")]
    public DateTime? Since { get; set; }

    /// <summary><para type="description">The end of the period.</para></summary>
    [Parameter]
    [Alias("To", "EndTime")]
    public DateTime? Until { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        NetBrainUsersClient users = Service.Users;
        string? tenantId = TenantId, domainId = DomainId;
        DateTimeOffset? since = Since is { } start ? new DateTimeOffset(start) : null;
        DateTimeOffset? until = Until is { } end ? new DateTimeOffset(end) : null;
        if (ParameterSetName == DetailSet)
        {
            string userName = UserName;
            string? server = AuthenticationServer;
            _ = TryWriteEach(ct => users.GetUsageDetailsAsync(userName, server, tenantId, domainId, since, until, ct), target: userName);
        }
        else
        {
            _ = TryWriteEach(ct => users.GetUsageReportAsync(tenantId, domainId, since, until, ct), target: Server);
        }
    }
}
