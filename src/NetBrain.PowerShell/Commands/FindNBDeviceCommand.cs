// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using System.Runtime.CompilerServices;
using Community.NetBrain.Search;
using Community.NetBrain.Services;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Finds devices whose names match a keyword, as NetBrain's search box does (R12 and later).</para>
/// <para type="description">Writes the devices' names, which pipe into Get-NBDevice. NetBrain reads the keyword's first 10 characters. Every match is written, a page of 100 at a time, unless -First stops sooner; -Skip starts further into NetBrain's results.</para>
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
        if (PagingParameters.IncludeTotalCount) WriteObject(PagingParameters.NewTotalCount(0, 0.0));
        string keyword = Keyword;
        (ulong first, ulong skip) = (PagingParameters.First, PagingParameters.Skip);
        _ = TryStream(ct => SearchAsync(r12.Search, keyword, first, skip, ct), keyword);
    }

    // NetBrain answers 10 to 100 names a call; a short page is the last.
    private static async IAsyncEnumerable<string> SearchAsync(NetBrainSearchClient search, string keyword, ulong first, ulong skip,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        int index = (int)Math.Min(skip, int.MaxValue);
        while (first > 0)
        {
            int page = (int)Math.Clamp(first, 10UL, 100UL);
            IReadOnlyList<string> names = await search.SearchDevicesAsync(keyword, page, index, cancellationToken).ConfigureAwait(false);
            foreach (string name in names.Take((int)Math.Min(first, (ulong)names.Count)))
            {
                yield return name;
                first--;
            }
            if (names.Count < page) yield break;
            index += names.Count;
        }
    }
}
