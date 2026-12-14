// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Aam;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets the AAM report: how each application path's last verification went (R12.1 and later).</para>
/// <para type="description">Every path in the domain unless -Application (and -PathName) narrows them, as the Export Report button does.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBAamReport")]
[OutputType(typeof(NetBrainAamReportEntry))]
public sealed class GetNBAamReportCommand : NetBrainAamCmdlet
{
    /// <summary><para type="description">The applications' names.</para></summary>
    [Parameter(Position = 0)]
    public string[]? Application { get; set; }

    /// <summary><para type="description">The paths' names, within the applications.</para></summary>
    [Parameter]
    public string[]? PathName { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (PathName is not null && Application is null)
        {
            WriteError(new ErrorRecord(new PSArgumentException("-PathName needs -Application."), "PathWithoutApplication", ErrorCategory.InvalidArgument, null));
            return;
        }
        if (Aam("Get-NBAamReport") is not { } aam) return;
        string[] paths = PathName ?? [];
        List<NetBrainAamPathSelection> selections = [.. (Application ?? []).Select(a => new NetBrainAamPathSelection { Application = a, Paths = paths })];
        _ = TryWriteEach(ct => aam.GetReportAsync(selections, ct));
    }
}
