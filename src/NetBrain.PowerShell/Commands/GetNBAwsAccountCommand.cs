// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.ApiServers;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets AWS accounts in API Server Manager, all or by id, AWS account id or name (R10.0a and later).</para>
/// <para type="description">NetBrain never answers an account's secret access key.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBAwsAccount", DefaultParameterSetName = "List")]
[OutputType(typeof(NetBrainAwsAccount))]
public sealed class GetNBAwsAccountCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The API server's id.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ParameterSetName = "ById", ValueFromPipelineByPropertyName = true)]
    public string Id { get; set; } = string.Empty;

    /// <summary><para type="description">Only the account with this AWS account id.</para></summary>
    [Parameter(ParameterSetName = "List")]
    public string? AccountId { get; set; }

    /// <summary><para type="description">Only the account with this name.</para></summary>
    [Parameter(ParameterSetName = "List")]
    public string? Name { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        NetBrainApiServersClient servers = Service.ApiServers;
        string id = Id;
        string? accountId = AccountId, name = Name;
        _ = ParameterSetName == "ById" ? TryWrite(ct => servers.GetAwsAccountAsync(id, ct), id) : TryWriteEach(ct => servers.GetAwsAccountsAsync(accountId, name, ct));
    }
}
