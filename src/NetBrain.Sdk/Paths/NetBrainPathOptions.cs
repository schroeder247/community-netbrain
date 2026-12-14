// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json.Serialization;

namespace Community.NetBrain.Paths;

/// <summary>
/// Represents the advanced settings of a path calculation (<c>advanced</c> in Calculate Path, <c>advancedOption</c> in a
/// triggered path map); a setting left <see langword="null"/> is not sent, so the server's default applies.
/// </summary>
public sealed record NetBrainPathOptions
{
    /// <summary>Gets whether the calculation runs in debug mode.</summary>
    public bool? DebugMode { get; init; }

    /// <summary>Gets whether the calculation goes on past a hop where an ACL denies the traffic.</summary>
    [JsonPropertyName("calcWhenDeniedByACL")]
    public bool? ContinueWhenDeniedByAcl { get; init; }

    /// <summary>Gets whether the calculation goes on past a hop where a policy denies the traffic.</summary>
    [JsonPropertyName("calcWhenDeniedByPolicy")]
    public bool? ContinueWhenDeniedByPolicy { get; init; }

    /// <summary>Gets whether the L3 active path is calculated (what the 8.x <see cref="NetBrainPathType.L3Active"/> asked for).</summary>
    [JsonPropertyName("calcL3ActivePath")]
    public bool? L3ActivePath { get; init; }

    /// <summary>Gets whether commands that take arguments are used.</summary>
    public bool? UseCommandsWithArguments { get; init; }

    /// <summary>Gets whether NetBrain's path fixup is applied.</summary>
    public bool? EnablePathFixup { get; init; }
}
