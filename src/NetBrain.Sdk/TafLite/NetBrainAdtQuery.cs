// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text;

namespace Community.NetBrain.TafLite;

/// <summary>
/// Which rows and columns of a TAF Lite ADT view to read. The pass key is a credential: <see cref="ToString"/> leaves it out.
/// </summary>
public sealed record NetBrainAdtQuery
{
    /// <summary>Gets the endpoint NetBrain made when the ADT view was added to TAF Lite.</summary>
    public required string Endpoint { get; init; }

    /// <summary>Gets the key that opens the ADT view.</summary>
    public required string PassKey { get; init; }

    /// <summary>Gets the devices whose rows to read, matched against the ADT's device column; every row when empty.</summary>
    public IReadOnlyList<string> FilterDevices { get; init => field = value ?? []; } = [];

    /// <summary>Gets the columns to read, by display name; every one when empty.</summary>
    public IReadOnlyList<string> Columns { get; init => field = value ?? []; } = [];

    /// <summary>Gets whether to read the data of the ADT's latest automatic refresh; NetBrain's default (no) when <see langword="null"/>.</summary>
    public bool? AutoRefresh { get; init; }

    /// <summary>Gets the rows to read, by column name and value, all of which a row must match.</summary>
    public IReadOnlyDictionary<string, string> RowFilter { get; init => field = value ?? new Dictionary<string, string>(); } = new Dictionary<string, string>();

    /// <summary>Gets how many rows a page holds; NetBrain's default (100) when <see langword="null"/>.</summary>
    public int? PageSize { get; init; }

    /// <summary>Gets which page to read, from 1; NetBrain's default (1) when <see langword="null"/>.</summary>
    public int? PageNumber { get; init; }

    // The compiler's ToString calls this in place of its own, which would print the pass key.
    [System.Diagnostics.CodeAnalysis.SuppressMessage("CodeQuality", "IDE0051:Remove unused private members", Justification = "The record's generated ToString calls it.")]
    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append("Endpoint = ").Append(Endpoint).Append(", PageNumber = ").Append(PageNumber).Append(", PageSize = ").Append(PageSize);
        return true;
    }
}
