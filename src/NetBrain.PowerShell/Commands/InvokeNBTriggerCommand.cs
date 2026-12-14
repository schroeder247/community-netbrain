// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Collections;
using System.Globalization;
using System.Management.Automation;
using System.Text.Json;
using Community.NetBrain.Triggers;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Triggers a diagnosis through a NetBrain API stub and writes the map it opened.</para>
/// <para type="description">-Map picks how the map opens, one object per mode NetBrain documents, such as [Community.NetBrain.Triggers.NetBrainTriggerSiteMap]@{ Device = 'SW4' } or [Community.NetBrain.Triggers.NetBrainTriggerPathMap]@{ Source = 'R3'; Destination = 'R2' }; the stub's trigger type must match it. -Setting adds further sections by NetBrain's names (ping_settings, retrieve_settings, incident_setting and the like) as hashtables. Pipe the result to Export-NBMap.</para>
/// </summary>
[Cmdlet(VerbsLifecycle.Invoke, "NBTrigger", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(NetBrainTriggerResult))]
public sealed class InvokeNBTriggerCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The API stub, as set up in NetBrain's API Stub Manager.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    public string StubName { get; set; } = string.Empty;

    /// <summary><para type="description">The tenant's id (Get-NBTenant).</para></summary>
    [Parameter(Mandatory = true, ValueFromPipelineByPropertyName = true)]
    public string TenantId { get; set; } = string.Empty;

    /// <summary><para type="description">The domain's id (Get-NBDomain).</para></summary>
    [Parameter(Mandatory = true, ValueFromPipelineByPropertyName = true)]
    public string DomainId { get; set; } = string.Empty;

    /// <summary><para type="description">The NetBrain user the diagnosis runs as; authentication-server\user for an external account.</para></summary>
    [Parameter(Mandatory = true)]
    public string User { get; set; } = string.Empty;

    /// <summary><para type="description">Who or what triggered the diagnosis; -User when left out.</para></summary>
    [Parameter]
    public string? TriggeredBy { get; set; }

    /// <summary><para type="description">The user's id.</para></summary>
    [Parameter]
    public string? UserId { get; set; }

    /// <summary><para type="description">The device the diagnosis is about.</para></summary>
    [Parameter(ValueFromPipelineByPropertyName = true)]
    [Alias("Hostname")]
    public string? Device { get; set; }

    /// <summary><para type="description">The device's interface the diagnosis is about.</para></summary>
    [Parameter(ValueFromPipelineByPropertyName = true)]
    public string? Interface { get; set; }

    /// <summary><para type="description">Whether the diagnosis runs now or when a user opens it.</para></summary>
    [Parameter]
    public NetBrainTriggerStubMode? StubMode { get; set; }

    /// <summary><para type="description">How long a real-time diagnosis that has not run waits before it turns on demand, such as 2h or 1d; a bare number is hours. NetBrain takes whole hours, so it is rounded up.</para></summary>
    [Parameter]
    [Alias("MaxWaitingHours")]
    [NetBrainDurationTransformation(3600)]
    [NetBrainDurationRange(1, 31536000)]
    public TimeSpan? MaxWaiting { get; set; }

    /// <summary><para type="description">How the map opens: a NetBrainTriggerDeviceMap, NetBrainTriggerSiteMap, NetBrainTriggerExistingMap, NetBrainTriggerPathMap, NetBrainTriggerEmptyMap, NetBrainTriggerLegacyContextMap, NetBrainTriggerAciContextMap, NetBrainTriggerQappMap or NetBrainTriggerDevicesMap, or a hashtable whose Mode names one, such as @{ Mode = 'MultipleDevices'; Devices = 'core1', 'core2' }.</para></summary>
    [Parameter]
    [NetBrainRecordTransformation(typeof(NetBrainTriggerMap))]
    public NetBrainTriggerMap? Map { get; set; }

    /// <summary><para type="description">Further sections of the body by NetBrain's names, such as @{ ping_settings = @(@{ source_type = 2; source = 'R1'; destination = '10.0.0.1' }) }.</para></summary>
    [Parameter]
    public Hashtable? Setting { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (!ShouldProcess(StubName, "Trigger diagnosis")) return;
        Dictionary<string, JsonElement>? sections = null;
        foreach (DictionaryEntry entry in Setting ?? [])
        {
            using JsonDocument section = JsonDocument.Parse(NetBrainPowerShellJson.ToJson(entry.Value));
            (sections ??= new(StringComparer.Ordinal))[Convert.ToString(entry.Key, CultureInfo.InvariantCulture) ?? string.Empty] = section.RootElement.Clone();
        }
        NetBrainTriggerRequest request = new()
        {
            TenantId = TenantId,
            DomainId = DomainId,
            StubName = StubName,
            User = User,
            TriggeredBy = TriggeredBy,
            UserId = UserId,
            Device = Device,
            Interface = Interface,
            StubMode = StubMode,
            MaxWaiting = MaxWaiting,
            Map = Map,
            AdditionalSettings = sections,
        };
        _ = TryWrite(ct => Service.Triggers.RunAsync(request, ct), StubName);
    }
}
