// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets a discovery task's seed addresses.</para>
/// <para type="description">One address per output line.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBDiscoverySeed")]
[OutputType(typeof(string))]
public sealed class GetNBDiscoverySeedCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The task, by name or id.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    [Alias("Name", "Id")]
    public string Task { get; set; } = string.Empty;

    /// <inheritdoc/>
    protected override void ProcessRecord() => _ = TryWriteEach(ct => Service.Discovery.GetSeedsAsync(Task, ct), target: Task);
}
