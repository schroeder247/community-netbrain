// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Catalog;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Lists the endpoints NetBrain documents, and which release families document each.</para>
/// <para type="description">Read from NetBrain's documentation at the commits the module pins. Pipe an entry to Invoke-NBApi to call it (fill in its path parameters first). With a connection and no -ServiceVersion, lists what the connected server's family documents.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBApiEndpoint")]
[OutputType(typeof(NetBrainEndpoint))]
public sealed class GetNBApiEndpointCommand : NetBrainCmdlet
{
    /// <summary><para type="description">Only what this family documents.</para></summary>
    [Parameter]
    public NetBrainServiceVersion? ServiceVersion { get; set; }

    /// <summary><para type="description">Every family's endpoints, ignoring the current connection.</para></summary>
    [Parameter]
    public SwitchParameter All { get; set; }

    /// <summary><para type="description">The documentation area, such as 'Site Management'; wildcards allowed.</para></summary>
    [Parameter]
    [SupportsWildcards]
    public string? Area { get; set; }

    /// <summary><para type="description">The page name, such as 'Get Site Devices'; wildcards allowed.</para></summary>
    [Parameter(Position = 0)]
    [SupportsWildcards]
    public string? Name { get; set; }

    /// <summary><para type="description">The path; wildcards allowed.</para></summary>
    [Parameter]
    [SupportsWildcards]
    public string? Path { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        NetBrainServiceVersion? version = ServiceVersion ?? (All ? null : Context.Current?.ServiceVersion);
        WildcardPattern? area = Area is null ? null : new WildcardPattern(Area, WildcardOptions.IgnoreCase);
        WildcardPattern? name = Name is null ? null : new WildcardPattern(Name, WildcardOptions.IgnoreCase);
        WildcardPattern? path = Path is null ? null : new WildcardPattern(Path, WildcardOptions.IgnoreCase);
        foreach (NetBrainEndpoint endpoint in NetBrainEndpointCatalog.Default)
        {
            if (version is { } v && !endpoint.IsAvailableIn(v)) continue;
            if (area?.IsMatch(endpoint.Area) == false || name?.IsMatch(endpoint.Name) == false || path?.IsMatch(endpoint.Path) == false) continue;
            WriteObject(endpoint);
        }
    }
}
