// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Tests whether the signed-in user holds NetBrain privileges (R10.1 and later).</para>
/// <para type="description">Names privileges as the user management screens do with the spaces taken out and the first letter lowercase, such as accessToLiveNetwork. -TenantId and -DomainId are for tenant and domain privileges. Writes each privilege's Permission and Granted.</para>
/// </summary>
[Cmdlet(VerbsDiagnostic.Test, "NBPermission")]
[OutputType(typeof(PSObject))]
public sealed class TestNBPermissionCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The privileges.</para></summary>
    [Parameter(Mandatory = true, Position = 0)]
    public string[] Permission { get; set; } = [];

    /// <summary><para type="description">The tenant's id, for tenant and domain privileges.</para></summary>
    [Parameter]
    public string? TenantId { get; set; }

    /// <summary><para type="description">The domain's id, for domain privileges.</para></summary>
    [Parameter]
    public string? DomainId { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (Require<Services.NetBrainR11Service>("Test-NBPermission") is not { } r11) return;
        string[] names = Permission;
        string? tenantId = TenantId, domainId = DomainId;
        _ = TryWriteEach<PSObject>(async ct =>
        {
            IReadOnlyDictionary<string, bool> held = await r11.TriggeredAutomation.CheckPermissionsAsync(names, tenantId, domainId, ct).ConfigureAwait(false);
            return [.. held.Select(p =>
            {
                PSObject row = new();
                row.Properties.Add(new PSNoteProperty("Permission", p.Key));
                row.Properties.Add(new PSNoteProperty("Granted", p.Value));
                return row;
            })];
        });
    }
}
