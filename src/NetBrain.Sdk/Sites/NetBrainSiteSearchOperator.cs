// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Sites;

/// <summary>
/// Compares a device field with a condition's expression in a site's dynamic search (<c>operator</c>). NetBrain's table
/// gives a code different meanings by the schema's type; the names here follow it. Codes it does not list can be cast.
/// </summary>
/// <remarks>
/// The table lists codes 0, 1, 4 and 5 only, and gives code 1 for strings as "does not contain" but code 5 as "does not
/// match", the reverse of what the names suggest; R11.1a to R13 agree on it (Create Dynamic Search API; docs/upstream-defects.md, NB-API-039).
/// </remarks>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1027:Mark enums with FlagsAttribute", Justification = "NetBrain's operator codes, one per condition; they do not combine.")]
public enum NetBrainSiteSearchOperator
{
    /// <summary>Matches any (select schemas such as <c>mainType</c> and <c>subType</c>), matches (strings, IP addresses, integers), or is (Booleans).</summary>
    Matches = 0,

    /// <summary>Does not match any (select schemas, IP addresses, integers); for strings NetBrain's table calls this code "does not contain".</summary>
    DoesNotMatchAny = 1,

    /// <summary>Contains (strings).</summary>
    Contains = 4,

    /// <summary>Does not match (strings), as NetBrain's table gives it.</summary>
    DoesNotMatch = 5,
}
