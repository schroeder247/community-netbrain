// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.ApiServers;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets Azure accounts in API Server Manager, all or by endpoint or name (R10.1 and later).</para>
/// <para type="description">NetBrain never answers an account's secret.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBAzureAccount")]
[OutputType(typeof(NetBrainAzureAccount))]
public sealed class GetNBAzureAccountCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">Only the account with this endpoint (client or VM id).</para></summary>
    [Parameter]
    public string? AccountId { get; set; }

    /// <summary><para type="description">Only the account with this name.</para></summary>
    [Parameter]
    public string? Name { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        string? accountId = AccountId, name = Name;
        NetBrainApiServersClient servers = Service.ApiServers;
        _ = TryWriteEach(ct => servers.GetAzureAccountsAsync(accountId, name, ct));
    }
}
