// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Users;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets the device access policies of the current domain, or those a user holds.</para>
/// <para type="description">A name without wildcards asks NetBrain for that policy (an error when there is none); a name with wildcards, or none, lists every policy and keeps those that match. With -UserName, the user's policies.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBDeviceAccessPolicy", DefaultParameterSetName = NameSet)]
[OutputType(typeof(NetBrainDeviceAccessPolicy))]
public sealed class GetNBDeviceAccessPolicyCommand : NetBrainServerCmdlet
{
    private const string NameSet = "Name";
    private const string UserSet = "User";

    /// <summary><para type="description">The policy name; wildcards allowed.</para></summary>
    [Parameter(Position = 0, ParameterSetName = NameSet, ValueFromPipelineByPropertyName = true)]
    [Alias("PolicyName")]
    [SupportsWildcards]
    public string? Name { get; set; }

    /// <summary><para type="description">A user, whose policies are listed.</para></summary>
    [Parameter(Mandatory = true, ParameterSetName = UserSet, ValueFromPipelineByPropertyName = true)]
    public string UserName { get; set; } = string.Empty;

    /// <summary><para type="description">The user's authentication server (NetBrain for a local account); every server when left out.</para></summary>
    [Parameter(ParameterSetName = UserSet, ValueFromPipelineByPropertyName = true)]
    public string? AuthenticationServer { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        NetBrainDeviceAccessPoliciesClient policies = Service.DeviceAccessPolicies;
        if (ParameterSetName == UserSet)
        {
            string userName = UserName;
            string? server = AuthenticationServer;
            // NetBrain answers the user's policies by name; the policies themselves come from the domain's list.
            _ = TryWriteEach<NetBrainDeviceAccessPolicy>(async ct =>
            {
                HashSet<string> held = new(await policies.ListUserPoliciesAsync(userName, server, ct).ConfigureAwait(false), StringComparer.OrdinalIgnoreCase);
                return held.Count == 0 ? [] : [.. (await policies.ListAsync(ct).ConfigureAwait(false)).Where(p => held.Contains(p.Name))];
            }, target: userName);
            return;
        }
        if (Name is { } name && !WildcardPattern.ContainsWildcardCharacters(name))
        {
            _ = TryWrite(async ct => await policies.GetAsync(name, ct).ConfigureAwait(false)
                ?? throw new NetBrainApiException(NetBrainApiErrorKind.NotFound, "The current domain has no device access policy named '" + name + "'."), name);
            return;
        }
        WildcardPattern? pattern = Name is null ? null : new WildcardPattern(Name, WildcardOptions.IgnoreCase);
        _ = TryWriteEach(ct => policies.ListAsync(ct), p => pattern?.IsMatch(p.Name) ?? true, Server);
    }
}
