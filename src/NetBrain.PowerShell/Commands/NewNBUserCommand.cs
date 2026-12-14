// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using System.Net;
using System.Security;
using Community.NetBrain.Users;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Creates a NetBrain user account.</para>
/// <para type="description">A local account needs -Password; an external one names its -AuthenticationServer and -ExternalUserIdentity. A user who is not a system administrator needs -Tenant. The password is taken as a SecureString and never written out.</para>
/// </summary>
[Cmdlet(VerbsCommon.New, "NBUser", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(void))]
public sealed class NewNBUserCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The user name.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    [Alias("UserName")]
    public string Name { get; set; } = string.Empty;

    /// <summary><para type="description">The email address.</para></summary>
    [Parameter(Mandatory = true, ValueFromPipelineByPropertyName = true)]
    public string Email { get; set; } = string.Empty;

    /// <summary><para type="description">The first name.</para></summary>
    [Parameter(Mandatory = true, ValueFromPipelineByPropertyName = true)]
    public string FirstName { get; set; } = string.Empty;

    /// <summary><para type="description">The last name.</para></summary>
    [Parameter(Mandatory = true, ValueFromPipelineByPropertyName = true)]
    public string LastName { get; set; } = string.Empty;

    /// <summary><para type="description">The password (6 to 128 characters by default).</para></summary>
    [Parameter]
    public SecureString? Password { get; set; }

    /// <summary><para type="description">The authentication server of an external account.</para></summary>
    [Parameter(ValueFromPipelineByPropertyName = true)]
    public string? AuthenticationServer { get; set; }

    /// <summary><para type="description">The account's identity on its external authentication server.</para></summary>
    [Parameter]
    public string? ExternalUserIdentity { get; set; }

    /// <summary><para type="description">The phone number.</para></summary>
    [Parameter(ValueFromPipelineByPropertyName = true)]
    public string? PhoneNumber { get; set; }

    /// <summary><para type="description">The department.</para></summary>
    [Parameter(ValueFromPipelineByPropertyName = true)]
    public string? Department { get; set; }

    /// <summary><para type="description">The description.</para></summary>
    [Parameter(ValueFromPipelineByPropertyName = true)]
    public string? Description { get; set; }

    /// <summary><para type="description">Lets the user change their own password.</para></summary>
    [Parameter]
    [Alias("AllowChangePassword")]
    public SwitchParameter AllowCredentialChange { get; set; }

    /// <summary><para type="description">Makes the user a system administrator.</para></summary>
    [Parameter]
    [Alias("IsSystemAdmin")]
    public SwitchParameter SystemAdmin { get; set; }

    /// <summary><para type="description">When the account expires, in the form the server takes.</para></summary>
    [Parameter]
    public string? DeactivatedTime { get; set; }

    /// <summary><para type="description">The tenants the user can reach, such as @{ TenantName = 'Initial Tenant'; IsTenantAdmin = $true }, or @{ TenantName = 'Initial Tenant'; Domains = @{ DomainName = 'Production'; DomainRoles = 'domainUser' } }.</para></summary>
    [Parameter]
    [NetBrainRecordTransformation(typeof(NetBrainUserTenantAccess))]
    public NetBrainUserTenantAccess[]? Tenant { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (!ShouldProcess(Name, "Create user")) return;
        NetBrainUserDefinition user = new(Name, Email, FirstName, LastName)
        {
            Password = Password is null ? null : new NetworkCredential(string.Empty, Password).Password,
            AuthenticationServer = AuthenticationServer,
            ExternalUserIdentity = ExternalUserIdentity,
            PhoneNumber = PhoneNumber,
            Department = Department,
            Description = Description,
            AllowChangePassword = AllowCredentialChange.IsPresent,
            IsSystemAdmin = SystemAdmin.IsPresent,
            DeactivatedTime = DeactivatedTime,
            Tenants = Tenant,
        };
        NetBrainUsersClient users = Service.Users;
        _ = TryRun(ct => users.CreateAsync(user, ct), Name);
    }
}
