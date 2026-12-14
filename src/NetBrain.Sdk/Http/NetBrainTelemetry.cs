// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Diagnostics;

namespace Community.NetBrain.Http;

/// <summary>The SDK's trace source: one span per NetBrain call, named by its endpoint template.</summary>
internal static class NetBrainTelemetry
{
    /// <summary>The <see cref="ActivitySource"/> name; subscribe with <c>Community.NetBrain.*</c>.</summary>
    public const string SourceName = "Community.NetBrain.Api";

    public static readonly ActivitySource Source = new(SourceName, typeof(NetBrainTelemetry).Assembly.GetName().Version?.ToString());
}
