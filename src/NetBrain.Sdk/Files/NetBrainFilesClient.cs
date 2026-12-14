// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Http;
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.Files;

/// <summary>
/// Reads NetBrain's file tree (File Download): folders, maps, dashboards and uploaded files, and downloads files and
/// folders (R11.1b and later). Listing a folder works in every release, but releases before R11.1b document only
/// folders, maps and dashboards: on those, ask for those kinds rather than every kind.
/// </summary>
public class NetBrainFilesClient
{
    private static readonly NetBrainFileType[] s_every = [NetBrainFileType.Folder, NetBrainFileType.Map, NetBrainFileType.Dashboard, NetBrainFileType.WindowsFile];

    private readonly NetBrainTransport? _transport;

    /// <summary>Initializes a client for a mock, which overrides the members it uses.</summary>
    protected NetBrainFilesClient()
    {
    }

    internal NetBrainFilesClient(NetBrainTransport transport) => _transport = transport;

    private protected NetBrainTransport Transport =>
        _transport ?? throw new InvalidOperationException("This client was made for a mock; override the members the test uses.");

    /// <summary>Lists a folder's items (<c>POST /V1/CMDB/Files/</c>).</summary>
    /// <param name="folderId">The folder's id; the public root folder when <see langword="null"/>.</param>
    /// <param name="types">The kinds to list; every kind when <see langword="null"/> or empty.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The items, named by their full paths.</returns>
    public virtual Task<IReadOnlyList<NetBrainFileItem>> GetAllAsync(string? folderId = null, IEnumerable<NetBrainFileType>? types = null, CancellationToken cancellationToken = default)
    {
        int[] kinds = [.. (types?.Distinct().ToArray() is { Length: > 0 } chosen ? chosen : s_every).Select(t => (int)t)];
        return Transport.SendAsync(NetBrainRequest.Post("/V1/CMDB/Files/").Body(new FileListRequest(folderId ?? string.Empty, kinds), FilesJsonContext.Default.FileListRequest),
            FilesJsonContext.Default.FileItemsEnvelope, static reply => (IReadOnlyList<NetBrainFileItem>)(reply.Items ?? []), cancellationToken);
    }

    /// <summary>Answers a folder's id by its path, such as <c>Public/OpenTopo</c> (<c>POST /V1/CMDB/Files/GetFolderIdByFolderPath</c>, R11.1b and later).</summary>
    /// <param name="folderPath">The folder's path.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The folder's id.</returns>
    /// <exception cref="NetBrainNotFoundException">NetBrain answered no folder id for the path.</exception>
    public virtual Task<string> GetFolderIdAsync(string folderPath, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(folderPath);
        return Transport.SendAsync(NetBrainRequest.Post("/V1/CMDB/Files/GetFolderIdByFolderPath").Body(new FolderPathRequest(folderPath), FilesJsonContext.Default.FolderPathRequest),
            FilesJsonContext.Default.FolderIdEnvelope,
            reply => string.IsNullOrEmpty(reply.FolderId) ? throw new NetBrainNotFoundException("NetBrain answered no folder id for '" + folderPath + "'.") : reply.FolderId, cancellationToken);
    }

    /// <summary>Answers a folder's id by its path, or <see langword="null"/> when NetBrain has no folder there (R11.1b and later).</summary>
    /// <param name="folderPath">The folder's path, such as <c>Public/OpenTopo</c>.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The folder's id, or <see langword="null"/>.</returns>
    public virtual Task<string?> FindFolderIdAsync(string folderPath, CancellationToken cancellationToken = default) =>
        NetBrainFind.OrNullAsync(GetFolderIdAsync(folderPath, cancellationToken));

    /// <summary>Lists the files in a folder, by its path (<c>POST /V1/CMDB/Files/BinaryFiles/GetAllFilesByFolderPath</c>, R11.1b and later).</summary>
    /// <param name="folderPath">The folder's path, such as <c>Public/OpenTopo</c>.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The files, named by their full paths.</returns>
    public virtual Task<IReadOnlyList<NetBrainFileItem>> GetAllByPathAsync(string folderPath, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(folderPath);
        return Transport.SendAsync(NetBrainRequest.Post("/V1/CMDB/Files/BinaryFiles/GetAllFilesByFolderPath").Body(new FolderPathRequest(folderPath), FilesJsonContext.Default.FolderPathRequest),
            FilesJsonContext.Default.FileItemsEnvelope, static reply => (IReadOnlyList<NetBrainFileItem>)(reply.Items ?? []), cancellationToken);
    }

    /// <summary>Downloads a file, or a folder, to <paramref name="destination"/> (<c>GET /V1/CMDB/Files/BinaryFiles/download/{fileIdOrFolderId}</c>, R11.1b and later).</summary>
    /// <param name="fileIdOrFolderId">The file's or folder's id in the file tree.</param>
    /// <param name="destination">Where to write the file.</param>
    /// <param name="cancellationToken">Cancels the download.</param>
    /// <returns>The file name NetBrain gives, if any.</returns>
    /// <remarks>The id goes in the path, as the URL line and examples put it; the table calls it a query parameter (docs/upstream-defects.md, NB-API-079).</remarks>
    public virtual Task<string?> DownloadAsync(string fileIdOrFolderId, Stream destination, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fileIdOrFolderId);
        return Transport.DownloadAsync(NetBrainRequest.Get("/V1/CMDB/Files/BinaryFiles/download/{fileIdOrFolderId}").Route("fileIdOrFolderId", fileIdOrFolderId), destination, cancellationToken);
    }
}
