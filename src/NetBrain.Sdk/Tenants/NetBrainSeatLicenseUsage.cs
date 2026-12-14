// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Tenants;

/// <summary>Represents a domain's use of seat licences.</summary>
public sealed record NetBrainSeatLicenseUsage
{
    /// <summary>Gets the seats in use now.</summary>
    public NetBrainSeatCount? Current { get; init; }

    /// <summary>
    /// Gets the most seats used at once per period, as NetBrain words them: its example keys <c>30Days</c>, <c>l7Days</c>
    /// and <c>today</c> to strings such as <c>68/101</c>, none of which its page explains (docs/upstream-defects.md, NB-API-065).
    /// </summary>
    public IReadOnlyDictionary<string, string> HistoryOfMaxConcurrent { get; init => field = value ?? System.Collections.ObjectModel.ReadOnlyDictionary<string, string>.Empty; } = System.Collections.ObjectModel.ReadOnlyDictionary<string, string>.Empty;
}
