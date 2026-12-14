// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Http;

/// <summary>
/// Turns a read by key that throws when nothing matches into one that answers <see langword="null"/> (ADR 0009 §7).
/// Only NetBrain's own "not found" counts: a status code NetBrain sent, or <see cref="NetBrainNotFoundException"/>. A bare
/// HTTP 404, which means the release doesn't serve the call, still throws.
/// </summary>
internal static class NetBrainFind
{
    public static async Task<T?> OrNullAsync<T>(Task<T> read)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(read);
        try
        {
            return await read.ConfigureAwait(false);
        }
        catch (NetBrainNotFoundException)
        {
            return null;
        }
        catch (NetBrainApiException refused) when (refused.Kind == NetBrainApiErrorKind.NotFound && refused.StatusCode != 0)
        {
            return null;
        }
    }
}
