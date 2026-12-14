// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.PowerShell;

/// <summary>Saves a download to a file, or into a folder under the name NetBrain gives, leaving no partial file behind.</summary>
internal static class NetBrainFileSave
{
    /// <summary>Writes the download to <paramref name="target"/>, a file, or an existing folder to put NetBrain's file name (or <paramref name="fallbackName"/>) in.</summary>
    public static async Task<FileInfo> SetAsync(string target, string fallbackName, Func<Stream, CancellationToken, Task<string?>> download, CancellationToken cancellationToken)
    {
        bool folder = Directory.Exists(target);
        // Written beside the target first, so a refusal or a broken download leaves no partial file behind.
        string partial = folder ? Path.Combine(target, Guid.NewGuid().ToString("N") + ".partial") : target + ".partial";
        try
        {
            string? name;
            FileStream stream = new(partial, FileMode.Create, FileAccess.Write, FileShare.None, 81920, useAsync: true);
            await using (stream.ConfigureAwait(false))
            {
                name = await download(stream, cancellationToken).ConfigureAwait(false);
            }
            string file = folder ? Path.Combine(target, name ?? fallbackName) : target;
            File.Move(partial, file, overwrite: true);
            return new FileInfo(file);
        }
        finally
        {
            if (File.Exists(partial)) File.Delete(partial);
        }
    }

    /// <summary>A fallback file name made from an id, with anything a file name cannot hold replaced.</summary>
    public static string Name(string id, string extension)
    {
        char[] invalid = Path.GetInvalidFileNameChars();
        return new string([.. id.Select(c => invalid.Contains(c) ? '_' : c)]) + extension;
    }
}
