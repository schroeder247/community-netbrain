// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using System.Net;
using System.Security;
using Community.NetBrain.ApiServers;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Adds an AWS account to API Server Manager, key-based or role-based (R10.0a and later).</para>
/// <para type="description">Key-based: -AccessKeyId and -SecretAccessKey. Role-based: -RoleName and -ExternalId, and optionally -SessionName. -FrontServer names the front server or group that reaches AWS. Writes the new API server's id.</para>
/// </summary>
[Cmdlet(VerbsCommon.New, "NBAwsAccount", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium, DefaultParameterSetName = "KeyBased")]
[OutputType(typeof(string))]
public sealed class NewNBAwsAccountCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The AWS account's id, its endpoint.</para></summary>
    [Parameter(Mandatory = true, Position = 0)]
    public string AccountId { get; set; } = string.Empty;

    /// <summary><para type="description">The API server's name.</para></summary>
    [Parameter(Mandatory = true, Position = 1)]
    public string Name { get; set; } = string.Empty;

    /// <summary><para type="description">The front server or group that reaches AWS.</para></summary>
    [Parameter(Mandatory = true)]
    public string FrontServer { get; set; } = string.Empty;

    /// <summary><para type="description">The API server's description.</para></summary>
    [Parameter]
    public string? Description { get; set; }

    /// <summary><para type="description">The access key id, for key-based access.</para></summary>
    [Parameter(Mandatory = true, ParameterSetName = "KeyBased")]
    public string AccessKeyId { get; set; } = string.Empty;

    /// <summary><para type="description">The secret access key, for key-based access.</para></summary>
    [Parameter(Mandatory = true, ParameterSetName = "KeyBased")]
    public SecureString SecretAccessKey { get; set; } = null!;

    /// <summary><para type="description">The role to assume, for role-based access.</para></summary>
    [Parameter(Mandatory = true, ParameterSetName = "RoleBased")]
    public string RoleName { get; set; } = string.Empty;

    /// <summary><para type="description">The role's external id.</para></summary>
    [Parameter(Mandatory = true, ParameterSetName = "RoleBased")]
    public string ExternalId { get; set; } = string.Empty;

    /// <summary><para type="description">The role session's name.</para></summary>
    [Parameter(ParameterSetName = "RoleBased")]
    public string? SessionName { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (!ShouldProcess(Name, "Add an AWS account")) return;
        bool keys = ParameterSetName == "KeyBased";
        NetBrainAwsAccountDefinition account = new()
        {
            AccountId = AccountId,
            Name = Name,
            FrontServerAndGroupId = FrontServer,
            AccessMethod = keys ? NetBrainAwsAccessMethod.KeyBased : NetBrainAwsAccessMethod.RoleBased,
            Description = Description,
            AccessKeyId = keys ? AccessKeyId : null,
            SecretAccessKey = keys ? new NetworkCredential(string.Empty, SecretAccessKey).Password : null,
            RoleName = keys ? null : RoleName,
            ExternalId = keys ? null : ExternalId,
            SessionName = keys ? null : SessionName,
        };
        _ = TryWrite(ct => Service.ApiServers.CreateAwsAccountAsync(account, ct), Name);
    }
}
