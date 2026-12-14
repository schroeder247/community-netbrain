// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Services;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Finds devices whose names match a keyword, as NetBrain's search box does (R12 and later).</para>
/// <para type="description">Writes the devices' names, for Get-NBDevice. NetBrain reads the keyword's first 10 characters and answers 50 names unless -Limit (10 to 100) says otherwise; -Index starts further into its results.</para>
/// </summary>
[Cmdlet(VerbsCommon.Find, "NBDevice")]
[OutputType(typeof(string))]
public sealed class FindNBDeviceCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The keyword.</para></summary>
    [Parameter(Mandatory = true, Position = 0)]
    public string Keyword { get; set; } = string.Empty;

    /// <summary><para type="description">How many names to answer, 10 to 100.</para></summary>
    [Parameter]
    [ValidateRange(10, 100)]
    public int? Limit { get; set; }

    /// <summary><para type="description">Where to start in NetBrain's results.</para></summary>
    [Parameter]
    [ValidateRange(0, int.MaxValue)]
    public int? Index { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (Require<NetBrainR12Service>("Find-NBDevice") is not { } r12) return;
        string keyword = Keyword;
        int? limit = Limit, index = Index;
        _ = TryWriteEach(ct => r12.Search.SearchDevicesAsync(keyword, limit, index, ct), target: keyword);
    }
}
