// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.Triggers;

/// <summary>Represents the context map of a Cisco ACI device (mode 6, <c>context_map_cisco_aci_device_para</c>).</summary>
/// <param name="Apic">The APIC the device belongs to.</param>
public sealed record NetBrainTriggerAciContextMap(string Apic) : NetBrainTriggerMap
{
    /// <summary>Gets the APIC the device belongs to.</summary>
    public string Apic { get; init; } = !string.IsNullOrWhiteSpace(Apic) ? Apic : throw new ArgumentException("Name the APIC.", nameof(Apic));

    /// <inheritdoc/>
    public override NetBrainTriggerMapMode Mode => NetBrainTriggerMapMode.CiscoAciDeviceContext;

    /// <summary>Gets the device; the request's <see cref="NetBrainTriggerRequest.Device"/> when <see langword="null"/>.</summary>
    public string? Device { get; init; }

    /// <summary>Gets the pod id.</summary>
    public string? PodId { get; init; }

    /// <summary>Gets the ACI tenant's name.</summary>
    public string? TenantName { get; init; }

    /// <summary>Gets the VRF's name.</summary>
    public string? VrfName { get; init; }

    /// <summary>Gets the application's name.</summary>
    public string? ApplicationName { get; init; }

    internal override TriggerMapWire ToWire() => new()
    {
        MapCreateMode = (int)Mode,
        AciPara = new(Apic, Device, PodId, TenantName, VrfName, ApplicationName),
    };
}
