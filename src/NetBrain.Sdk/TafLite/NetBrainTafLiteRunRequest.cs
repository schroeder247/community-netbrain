// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text;

namespace Community.NetBrain.TafLite;

/// <summary>
/// A TAF Lite run: the ADT view's endpoint and pass key, which rows and Network Intent columns to run, and how.
/// The pass key is a credential: <see cref="ToString"/> leaves it out.
/// </summary>
public sealed record NetBrainTafLiteRunRequest
{
    /// <summary>Gets the endpoint NetBrain made when the ADT view was added to TAF Lite, such as <c>T100007</c>.</summary>
    public required string Endpoint { get; init; }

    /// <summary>Gets the key that opens the ADT view.</summary>
    public required string PassKey { get; init; }

    /// <summary>Gets the devices whose rows to run, matched against the ADT's device column; every row when empty.</summary>
    public IReadOnlyList<string> FilterDevices { get; init => field = value ?? []; } = [];

    /// <summary>Gets the Network Intent columns to run, by display name; every one when empty.</summary>
    public IReadOnlyList<string> IntentColumns { get; init => field = value ?? []; } = [];

    /// <summary>Gets whether to keep the raw data; NetBrain's default (no) when <see langword="null"/>.</summary>
    public bool? RawData { get; init; }

    /// <summary>Gets which data the Network Intents read; NetBrain's default (live) when <see langword="null"/>.</summary>
    public NetBrainTafLiteDataSource? DataSource { get; init; }

    /// <summary>Gets the rows to run, by column name and value, all of which a row must match.</summary>
    public IReadOnlyDictionary<string, string> RowFilter { get; init => field = value ?? new Dictionary<string, string>(); } = new Dictionary<string, string>();

    /// <summary>Gets how many Network Intent columns may run; NetBrain's default (1) when <see langword="null"/>.</summary>
    public int? MaxIntentColumns { get; init; }

    // The compiler's ToString calls this in place of its own, which would print the pass key.
    [System.Diagnostics.CodeAnalysis.SuppressMessage("CodeQuality", "IDE0051:Remove unused private members", Justification = "The record's generated ToString calls it.")]
    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append("Endpoint = ").Append(Endpoint).Append(", FilterDevices = [").AppendJoin(", ", FilterDevices).Append("], IntentColumns = [").AppendJoin(", ", IntentColumns).Append(']');
        return true;
    }
}
