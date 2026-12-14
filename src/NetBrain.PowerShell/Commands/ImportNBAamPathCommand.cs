// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Aam;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Adds many paths, to applications named by name, in one call (R12.1 and later).</para>
/// <para type="description">Takes objects through the pipeline, such as the rows of Import-Csv, with Application, Name, Source and Destination, and optionally SourcePort, DestinationPort, Protocol and Group. Of duplicates NetBrain keeps the first; -Overwrite updates paths of the same name. Writes each path added.</para>
/// </summary>
[Cmdlet(VerbsData.Import, "NBAamPath", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(NetBrainAamBatchPath))]
public sealed class ImportNBAamPathCommand : NetBrainAamCmdlet
{
    private readonly List<(string Application, NetBrainAamPathDefinition Path)> _paths = [];

    /// <summary><para type="description">A path: an object with Application, Name, Source and Destination.</para></summary>
    [Parameter(Mandatory = true, ValueFromPipeline = true)]
    public PSObject InputObject { get; set; } = null!;

    /// <summary><para type="description">Updates paths of the same name.</para></summary>
    [Parameter]
    public SwitchParameter Overwrite { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        string? Field(params string[] names) =>
            names.Select(n => InputObject.Properties[n]?.Value).Select(Unwrap).FirstOrDefault(v => v is not null && v.ToString() is { Length: > 0 })?.ToString();
        string? application = Field("Application", "ApplicationName"), name = Field("Name", "PathName"), source = Field("Source"), destination = Field("Destination", "Dest");
        if (application is null || name is null || source is null || destination is null)
        {
            WriteError(new ErrorRecord(new PSArgumentException("A path needs Application, Name, Source and Destination."), "IncompletePath", ErrorCategory.InvalidArgument, InputObject));
            return;
        }
        string? group = Field("Group");
        _paths.Add((application, new NetBrainAamPathDefinition
        {
            Name = name,
            Source = source,
            Destination = destination,
            SourcePort = Field("SourcePort"),
            DestinationPort = Field("DestinationPort", "DestPort"),
            ProtocolKeyword = Field("Protocol", "ProtocolKeyword"),
            Group = group,
            RoutingScheme = group is null ? null : NetBrainAamRoutingScheme.Multicast,
        }));
    }

    /// <inheritdoc/>
    protected override void EndProcessing()
    {
        if (_paths.Count > 0 && Aam("Import-NBAamPath") is { } aam && ShouldProcess(string.Join(", ", _paths.Select(p => p.Application).Distinct()), "Add " + _paths.Count + " paths"))
        {
            List<NetBrainAamApplicationPaths> applications = [.. _paths.GroupBy(p => p.Application, StringComparer.Ordinal).Select(g => new NetBrainAamApplicationPaths { ApplicationName = g.Key, Paths = [.. g.Select(p => p.Path)] })];
            bool overwrite = Overwrite;
            _ = TryWriteEach(ct => aam.AddPathsInBatchAsync(applications, overwrite, ct));
        }
        base.EndProcessing();
    }
}
