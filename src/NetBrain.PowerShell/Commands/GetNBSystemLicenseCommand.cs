// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Services;
using Community.NetBrain.Tenants;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets the system's licence: module by module on R10.1 and later, licence nodes per tenant and domain on 8.02 to R10.0a.</para>
/// <para type="description">On R10.1 and later, each module's and network technology's most amount (MaximumAmount), the amount left to assign to tenants (AvailableAmount) and its status. On 8.02 to R10.0a, the system's licence nodes and each tenant's and domain's share: a tenant's used nodes are those assigned to its domains, and only a domain's used nodes are nodes in use.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBSystemLicense")]
[OutputType(typeof(NetBrainLicenseInfo), typeof(NetBrainLicenseNodes))]
public sealed class GetNBSystemLicenseCommand : NetBrainServerCmdlet
{
    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (Service is NetBrainV8Service v8)
        {
            NetBrainV8TenantsClient nodes = v8.Tenants;
            _ = TryWrite(ct => nodes.GetSystemLicenseAsync(ct), Server);
            return;
        }
        if (Require<NetBrainR11Service>("Get-NBSystemLicense") is not { } r11) return;
        NetBrainR11TenantsClient tenants = r11.Tenants;
        _ = TryWrite(ct => tenants.GetSystemLicenseAsync(ct), Server);
    }
}
