// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Users;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets NetBrain user accounts.</para>
/// <para type="description">A name without wildcards asks NetBrain for that account (an error when there is none); a name with wildcards, or none, lists every account and keeps those that match.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBUser")]
[OutputType(typeof(NetBrainUser))]
public sealed class GetNBUserCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The user name; wildcards allowed.</para></summary>
    [Parameter(Position = 0, ValueFromPipelineByPropertyName = true)]
    [Alias("UserName")]
    [SupportsWildcards]
    public string? Name { get; set; }

    /// <summary><para type="description">The account's authentication server (NetBrain for a local account), when two servers have the name.</para></summary>
    [Parameter(ValueFromPipelineByPropertyName = true)]
    public string? AuthenticationServer { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        NetBrainUsersClient users = Service.Users;
        if (Name is { } name && !WildcardPattern.ContainsWildcardCharacters(name))
        {
            string? server = AuthenticationServer;
            _ = TryWrite(async ct => await users.GetAsync(name, server, ct).ConfigureAwait(false)
                ?? throw new NetBrainApiException(NetBrainApiErrorKind.NotFound, "NetBrain has no user named '" + name + "'."), name);
            return;
        }
        WildcardPattern? pattern = Name is null ? null : new WildcardPattern(Name, WildcardOptions.IgnoreCase);
        _ = TryWriteEach(ct => users.ListAsync(ct), u => pattern?.IsMatch(u.UserName) ?? true, Server);
    }
}
