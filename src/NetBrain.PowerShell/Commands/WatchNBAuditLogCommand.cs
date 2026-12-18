// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.AuditLogs;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Follows NetBrain's audit log live: writes each entry as it is written, once (8.03 and later).</para>
/// <para type="description">Runs until Ctrl+C, or until a command downstream such as Select-Object -First has enough. Only entries written after it starts are written, unless -Since asks for earlier ones first. -Tenant, -Domain and -Module narrow them. It polls every 30 seconds by default, reading back ten minutes each time so late entries are not missed.</para>
/// </summary>
[Cmdlet(VerbsCommon.Watch, "NBAuditLog")]
[OutputType(typeof(NetBrainAuditLog))]
public sealed class WatchNBAuditLogCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The tenant, by id or name.</para></summary>
    [Parameter]
    [ArgumentCompleter(typeof(NetBrainTenantCompleter))]
    public string? Tenant { get; set; }

    /// <summary><para type="description">The domain, by id or name.</para></summary>
    [Parameter]
    [ArgumentCompleter(typeof(NetBrainDomainCompleter))]
    public string? Domain { get; set; }

    /// <summary><para type="description">The modules, such as Login or Device Management.</para></summary>
    [Parameter]
    public string[]? Module { get; set; }

    /// <summary><para type="description">Writes the entries since this time first. Times without a zone are local.</para></summary>
    [Parameter]
    public DateTime? Since { get; set; }

    /// <summary><para type="description">Seconds between polls.</para></summary>
    [Parameter]
    [ValidateRange(1, 3600)]
    public int PollIntervalSec { get; set; } = 30;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        NetBrainAuditLogFilter filter = new() { Tenant = Tenant, Domain = Domain, Modules = Module ?? [] };
        NetBrainWatchOptions options = NetBrainWatch.Options(PollIntervalSec, Since);
        NetBrainAuditLogsClient logs = Service.AuditLogs;
        _ = TryStream(ct => logs.WatchAsync(filter, options, ct));
    }
}
