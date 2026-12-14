// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Services;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Finds devices whose names match a keyword, as NetBrain's search box does (R12 and later).</para>
/// <para type="description">Writes every matching device's name as NetBrain answers it, for Get-NBDevice, asking 100 at a time; -First and -Skip take part of them, and reading stops once -First have been written. NetBrain reads the keyword's first 10 characters.</para>
/// </summary>
[Cmdlet(VerbsCommon.Find, "NBDevice", SupportsPaging = true)]
[OutputType(typeof(string))]
public sealed class FindNBDeviceCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The keyword.</para></summary>
    [Parameter(Mandatory = true, Position = 0)]
    public string Keyword { get; set; } = string.Empty;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (Require<NetBrainR12Service>("Find-NBDevice") is not { } r12) return;
        string keyword = Keyword;
        // NetBrain answers no total, so -IncludeTotalCount writes one of unknown accuracy.
        if (PagingParameters.IncludeTotalCount) WriteObject(PagingParameters.NewTotalCount(0, 0.0));
        int skip = (int)Math.Min(PagingParameters.Skip, int.MaxValue);
        int first = (int)Math.Min(PagingParameters.First, int.MaxValue);
        _ = TryStream(ct => r12.Search.EnumerateDevicesAsync(keyword, ct).Skip(skip).Take(first), keyword);
    }
}
