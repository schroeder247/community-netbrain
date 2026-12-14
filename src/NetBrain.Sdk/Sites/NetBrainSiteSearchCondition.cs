// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Sites;

/// <summary>
/// Represents one condition of a site's dynamic search: a device field (<see cref="Schema"/>), a comparison and a value.
/// Conditions are labelled A, B, C, … in order, for <see cref="NetBrainSiteDynamicSearch.Expression"/> to combine.
/// </summary>
public sealed record NetBrainSiteSearchCondition
{
    /// <summary>Gets the device field NetBrain compares, such as <c>subType</c>, <c>mgmtIP</c> or <c>intfs.speed</c>.</summary>
    public string Schema { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the comparison.</summary>
    public NetBrainSiteSearchOperator Operator { get; init; }

    /// <summary>Gets the value compared with, as text (<c>True</c> or <c>False</c> for a Boolean field).</summary>
    public string Expression { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets how NetBrain reads <see cref="Expression"/>; <see langword="null"/> leaves it to the schema.</summary>
    public NetBrainSiteSearchFieldType? FieldType { get; init; }
}
