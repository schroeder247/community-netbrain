// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Changes which virtual networks discovery leaves out of, or takes in from, an Azure account (R10.1 and later).</para>
/// <para type="description">The values are sent as NetBrain's page types them, as text.</para>
/// </summary>
[Cmdlet(VerbsCommon.Set, "NBAzureAccount", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(void))]
public sealed class SetNBAzureAccountCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The API server's id.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    public string Id { get; set; } = string.Empty;

    /// <summary><para type="description">The virtual networks to leave out.</para></summary>
    [Parameter]
    public string? ExcludedVirtualNetwork { get; set; }

    /// <summary><para type="description">The only virtual networks to take in.</para></summary>
    [Parameter]
    public string? IncludedVirtualNetwork { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (ExcludedVirtualNetwork is null && IncludedVirtualNetwork is null)
        {
            WriteError(new ErrorRecord(new PSArgumentException("Give -ExcludedVirtualNetwork, -IncludedVirtualNetwork or both."), "NoNetworks", ErrorCategory.InvalidArgument, null));
            return;
        }
        string id = Id;
        if (!ShouldProcess(id, "Change the Azure account's virtual networks")) return;
        string? excluded = ExcludedVirtualNetwork, included = IncludedVirtualNetwork;
        _ = TryRun(ct => Service.ApiServers.UpdateAzureAccountAsync(id, excluded, included, ct), id);
    }
}
