// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.PowerShell;

/// <summary>The options every Watch-NB* cmdlet builds from -PollIntervalSec and -Since.</summary>
internal static class NetBrainWatch
{
    /// <summary>The watch's options; a time without a zone is local.</summary>
    public static NetBrainWatchOptions Options(int pollIntervalSec, DateTime? since) => new()
    {
        Interval = TimeSpan.FromSeconds(pollIntervalSec),
        Since = since is not { } t ? null : t.Kind == DateTimeKind.Unspecified ? new DateTimeOffset(DateTime.SpecifyKind(t, DateTimeKind.Local)) : new DateTimeOffset(t),
    };
}
