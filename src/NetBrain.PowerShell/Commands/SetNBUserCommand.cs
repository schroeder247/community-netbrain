// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using System.Net;
using System.Security;
using Community.NetBrain.Users;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Changes a NetBrain user account.</para>
/// <para type="description">Only what is given changes; NetBrain never clears a field. NetBrain requires the email address and names on every change: those not given are taken from the piped account or read from the server first. The password is taken as a SecureString and never written out.</para>
/// </summary>
[Cmdlet(VerbsCommon.Set, "NBUser", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(void))]
public sealed class SetNBUserCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The user name.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    [Alias("UserName")]
    public string Name { get; set; } = string.Empty;

    /// <summary><para type="description">The account's authentication server (NetBrain for a local account), when two servers have the name.</para></summary>
    [Parameter(ValueFromPipelineByPropertyName = true)]
    public string? AuthenticationServer { get; set; }

    /// <summary><para type="description">The email address.</para></summary>
    [Parameter(ValueFromPipelineByPropertyName = true)]
    public string? Email { get; set; }

    /// <summary><para type="description">The first name.</para></summary>
    [Parameter(ValueFromPipelineByPropertyName = true)]
    public string? FirstName { get; set; }

    /// <summary><para type="description">The last name.</para></summary>
    [Parameter(ValueFromPipelineByPropertyName = true)]
    public string? LastName { get; set; }

    /// <summary><para type="description">A new password.</para></summary>
    [Parameter]
    public SecureString? Password { get; set; }

    /// <summary><para type="description">The phone number.</para></summary>
    [Parameter]
    public string? PhoneNumber { get; set; }

    /// <summary><para type="description">The department.</para></summary>
    [Parameter]
    public string? Department { get; set; }

    /// <summary><para type="description">The description.</para></summary>
    [Parameter]
    public string? Description { get; set; }

    /// <summary><para type="description">Whether the user may change their own password: -AllowCredentialChange or -AllowCredentialChange:$false.</para></summary>
    [Parameter]
    [Alias("AllowChangePassword")]
    public SwitchParameter AllowCredentialChange { get; set; }

    /// <summary><para type="description">Whether the user is a system administrator: -SystemAdmin or -SystemAdmin:$false.</para></summary>
    [Parameter]
    [Alias("IsSystemAdmin")]
    public SwitchParameter SystemAdmin { get; set; }

    /// <summary><para type="description">When the account expires, such as (Get-Date).AddDays(90); a time without a zone is local.</para></summary>
    [Parameter]
    public DateTime? DeactivatedTime { get; set; }

    /// <summary><para type="description">The tenants the user can reach, as for New-NBUser.</para></summary>
    [Parameter]
    [NetBrainRecordTransformation(typeof(NetBrainUserTenantAccess))]
    public NetBrainUserTenantAccess[]? Tenant { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (!ShouldProcess(Name, "Update user")) return;
        string name = Name;
        string? server = AuthenticationServer, email = Email, firstName = FirstName, lastName = LastName;
        NetBrainUserDefinition change = new()
        {
            UserName = name,
            Email = email ?? string.Empty,
            FirstName = firstName ?? string.Empty,
            LastName = lastName ?? string.Empty,
            Password = Password is null ? null : new NetworkCredential(string.Empty, Password).Password,
            AuthenticationServer = server,
            PhoneNumber = PhoneNumber,
            Department = Department,
            Description = Description,
            AllowChangePassword = MyInvocation.BoundParameters.ContainsKey(nameof(AllowCredentialChange)) ? AllowCredentialChange.IsPresent : null,
            IsSystemAdmin = MyInvocation.BoundParameters.ContainsKey(nameof(SystemAdmin)) ? SystemAdmin.IsPresent : null,
            DeactivatedTime = DeactivatedTime is { } expires ? new DateTimeOffset(expires) : null,
            Tenants = Tenant,
        };
        NetBrainUsersClient users = Service.Users;
        _ = TryRun(async ct =>
        {
            NetBrainUserDefinition user = change;
            if (email is null || firstName is null || lastName is null)
            {
                NetBrainUser current = await users.GetAsync(name, server, ct).ConfigureAwait(false);
                user = change with { Email = email ?? current.Email ?? string.Empty, FirstName = firstName ?? current.FirstName ?? string.Empty, LastName = lastName ?? current.LastName ?? string.Empty };
            }
            await users.UpdateAsync(user, ct).ConfigureAwait(false);
        }, name);
    }
}
