// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.DownloadLibraries;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets the NetBrain Download libraries visible in the domain, newest first (R13.0.1 and later).</para>
/// <para type="description">-Name narrows to the library of that exact name, case ignored. Needs Shared Resource Management in the current domain.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBDownloadLibrary")]
[OutputType(typeof(NetBrainDownloadLibrary))]
public sealed class GetNBDownloadLibraryCommand : NetBrainR13Cmdlet
{
    /// <summary><para type="description">The library's name.</para></summary>
    [Parameter(Position = 0)]
    public string? Name { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (R13("Get-NBDownloadLibrary") is not { } r13) return;
        string? name = Name;
        _ = TryWriteEach(ct => r13.DownloadLibraries.GetLibrariesAsync(name, ct));
    }
}
