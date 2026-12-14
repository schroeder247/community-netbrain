// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using System.Net;
using System.Security;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Changes an AWS account's access key id, secret access key, or both (R10.0a and later).</para>
/// <para type="description">Takes the account from Get-NBAwsAccount through the pipeline (its Id). Sends only the keys given: -AccessKeyId alone, -SecretAccessKey alone, or both. The secret access key is a SecureString and is never written.</para>
/// </summary>
[Cmdlet(VerbsCommon.Set, "NBAwsAccount", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(void))]
public sealed class SetNBAwsAccountCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The API server's id.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    public string Id { get; set; } = string.Empty;

    /// <summary><para type="description">The new access key id.</para></summary>
    [Parameter]
    public string? AccessKeyId { get; set; }

    /// <summary><para type="description">The new secret access key.</para></summary>
    [Parameter]
    public SecureString? SecretAccessKey { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (AccessKeyId is null && SecretAccessKey is null)
        {
            WriteError(new ErrorRecord(new PSArgumentException("Give -AccessKeyId, -SecretAccessKey or both."), "NoKey", ErrorCategory.InvalidArgument, null));
            return;
        }
        string id = Id;
        if (!ShouldProcess(id, "Change the AWS account's keys")) return;
        string? keyId = AccessKeyId, secret = SecretAccessKey is null ? null : new NetworkCredential(string.Empty, SecretAccessKey).Password;
        _ = TryRun(ct => Service.ApiServers.UpdateAwsAccountKeysAsync(id, keyId, secret, ct), id);
    }
}
