// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Collections;
using System.Management.Automation;
using System.Security;
using System.Text.Json;
using Community.NetBrain.TafLite;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets the rows of an ADT view added to TAF Lite, by its endpoint and pass key (R12 and later; needs a PA licence).</para>
/// <para type="description">Writes one object per row with the ADT's column names as its properties; -Raw writes one page as NetBrain answers it, with each column's type and each cell's whole shape. Reads every page, -PageSize rows (NetBrain's default is 100) at a time, writing rows as they arrive; -PageNumber reads that page only.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBAdtData")]
[OutputType(typeof(PSObject), typeof(NetBrainAdtData))]
public sealed class GetNBAdtDataCommand : NetBrainTafLiteCmdlet
{
    /// <summary><para type="description">The endpoint NetBrain made when the ADT view was added to TAF Lite.</para></summary>
    [Parameter(Mandatory = true, Position = 0)]
    public string Endpoint { get; set; } = string.Empty;

    /// <summary><para type="description">The key that opens the ADT view.</para></summary>
    [Parameter(Mandatory = true)]
    public SecureString PassKey { get; set; } = null!;

    /// <summary><para type="description">The devices whose rows to read, matched against the ADT's device column.</para></summary>
    [Parameter]
    public string[]? FilterDevice { get; set; }

    /// <summary><para type="description">The columns to read, by display name.</para></summary>
    [Parameter]
    public string[]? Column { get; set; }

    /// <summary><para type="description">The rows to read, as a hashtable of column names and values, all of which a row must match.</para></summary>
    [Parameter]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Usage", "CA2227:Collection properties should be read only", Justification = "A cmdlet parameter is set by PowerShell.")]
    public IDictionary? RowFilter { get; set; }

    /// <summary><para type="description">Reads the data of the ADT's latest automatic refresh.</para></summary>
    [Parameter]
    public SwitchParameter AutoRefresh { get; set; }

    /// <summary><para type="description">How many rows a page holds.</para></summary>
    [Parameter]
    [ValidateRange(1, 100000)]
    public int? PageSize { get; set; }

    /// <summary><para type="description">The one page to read, from 1; every page when left out (the first with -Raw).</para></summary>
    [Parameter]
    [ValidateRange(1, int.MaxValue)]
    public int? PageNumber { get; set; }

    /// <summary><para type="description">Writes the page as NetBrain answers it.</para></summary>
    [Parameter]
    public SwitchParameter Raw { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (Lite("Get-NBAdtData") is not { } lite) return;
        NetBrainAdtQuery query = new()
        {
            Endpoint = Endpoint,
            PassKey = Plain(PassKey),
            FilterDevices = FilterDevice ?? [],
            Columns = Column ?? [],
            RowFilter = Pairs(RowFilter),
            AutoRefresh = AutoRefresh.IsPresent ? true : null,
            PageSize = PageSize,
            PageNumber = PageNumber,
        };
        if (Raw)
        {
            _ = TryWrite(ct => lite.GetAdtDataAsync(query, ct), Endpoint);
            return;
        }
        if (PageNumber is not null)
        {
            _ = TryWriteEach<PSObject>(async ct =>
            {
                NetBrainAdtData data = await lite.GetAdtDataAsync(query, ct).ConfigureAwait(false);
                return [.. Enumerable.Range(0, data.Rows.Count).Select(i => Row(data.GetRow(i)))];
            }, target: Endpoint);
            return;
        }
        _ = TryStream(ct => lite.EnumerateAdtRowsAsync(query, ct).Select(Row), Endpoint);
    }

    private static PSObject Row(IReadOnlyList<KeyValuePair<string, JsonElement>> cells)
    {
        PSObject row = new();
        foreach (KeyValuePair<string, JsonElement> cell in cells)
            if (row.Properties[cell.Key] is null) row.Properties.Add(new PSNoteProperty(cell.Key, NetBrainPowerShellJson.ToPowerShell(cell.Value)));
        return row;
    }
}
