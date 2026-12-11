// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Services;
using Community.NetBrain.Tenants;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets the system's licence, module by module and network technology by technology (R10.1 and later).</para>
/// <para type="description">Each item's most amount (MaximumAmount), the amount left to assign to tenants (AvailableAmount) and its status. Up to R10.0a, Invoke-NBApi /V1/System/nodeinfo answers the 8.x form.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBSystemLicense")]
[OutputType(typeof(NetBrainLicenseInfo))]
public sealed class GetNBSystemLicenseCommand : NetBrainServerCmdlet
{
    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (Require<NetBrainR11Service>("Get-NBSystemLicense") is not { } r11) return;
        NetBrainR11TenantsClient tenants = r11.Tenants;
        _ = TryWrite(ct => tenants.GetSystemLicenseAsync(ct), Server);
    }
}
