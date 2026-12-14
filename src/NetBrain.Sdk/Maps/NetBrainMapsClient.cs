// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Http;

namespace Community.NetBrain.Maps;

/// <summary>
/// Exports and deletes maps (Map Management); the same in every release family. A map is named by its address, such as
/// <c>https://netbrain.example.com/map.html?t=…&amp;d=…&amp;id=…</c>; an address relative to the server, as a triggered
/// diagnosis answers it (<c>map.html?…</c>), is taken as relative to this client's server.
/// </summary>
public class NetBrainMapsClient
{
    private const string MapsPath = "/V1/CMDB/Maps";
    private readonly NetBrainTransport? _transport;

    /// <summary>Initializes a client for a mock, which overrides the members it uses.</summary>
    protected NetBrainMapsClient()
    {
    }

    internal NetBrainMapsClient(NetBrainTransport transport) => _transport = transport;

    private protected NetBrainTransport Transport =>
        _transport ?? throw new InvalidOperationException("This client was made for a mock; override the members the test uses.");

    /// <summary>Answers a map as a file (<c>GET /V1/CMDB/Maps</c>).</summary>
    /// <param name="mapUrl">The map's address.</param>
    /// <param name="format">The file format.</param>
    /// <param name="pages">The map pages to export, for <see cref="NetBrainMapFormat.Visio"/>; all when <see langword="null"/>.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The file's bytes.</returns>
    /// <exception cref="NetBrainApiException">The map was never saved or does not exist in the working domain (792010), or NetBrain refused the call.</exception>
    public virtual Task<byte[]> ExportAsync(Uri mapUrl, NetBrainMapFormat format = NetBrainMapFormat.Xmap, IReadOnlyList<string>? pages = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(mapUrl);
        NetBrainRequest request = NetBrainRequest.Get(MapsPath)
            .Query("url", Absolute(mapUrl))
            .Query("format", format switch
            {
                NetBrainMapFormat.Xmap => "xmap",
                NetBrainMapFormat.Visio => "visio",
                _ => throw new ArgumentOutOfRangeException(nameof(format), format, "Not a map format NetBrain documents."),
            })
            .Query("pages", pages);
        return Transport.SendAsync(request, PathsJsonContext.Default.MapExportEnvelope,
            static reply => reply.FileData ?? throw new InvalidDataException("NetBrain answered the export with no file."), cancellationToken);
    }

    /// <summary>Writes a map, as a file, to a stream (<c>GET /V1/CMDB/Maps</c>).</summary>
    /// <param name="mapUrl">The map's address.</param>
    /// <param name="destination">The stream to write the file to; left open.</param>
    /// <param name="format">The file format.</param>
    /// <param name="pages">The map pages to export, for <see cref="NetBrainMapFormat.Visio"/>; all when <see langword="null"/>.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes once the file is written.</returns>
    /// <exception cref="NetBrainApiException">The map was never saved or does not exist in the working domain (792010), or NetBrain refused the call.</exception>
    /// <remarks>NetBrain answers the file inside its JSON reply, so the file is read whole before it is written.</remarks>
    public virtual async Task ExportAsync(Uri mapUrl, Stream destination, NetBrainMapFormat format = NetBrainMapFormat.Xmap, IReadOnlyList<string>? pages = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(destination);
        if (!destination.CanWrite) throw new ArgumentException("The stream cannot be written.", nameof(destination));
        byte[] content = await ExportAsync(mapUrl, format, pages, cancellationToken).ConfigureAwait(false);
        await destination.WriteAsync(content, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Deletes a map (<c>DELETE /V1/CMDB/Maps</c>).</summary>
    /// <param name="mapUrl">The map's address.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    /// <remarks>
    /// NetBrain's heading writes the address as a path segment (<c>/V1/CMDB/Maps/{?url}</c>); its URL line and examples
    /// send it as the <c>url</c> query parameter, as this does (docs/upstream-defects.md).
    /// </remarks>
    public virtual Task DeleteAsync(Uri mapUrl, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(mapUrl);
        return Transport.SendAsync(NetBrainRequest.Delete(MapsPath).Query("url", Absolute(mapUrl)), cancellationToken);
    }

    /// <summary>Answers the map's address as NetBrain takes it: absolute, on this client's server when it was relative.</summary>
    private string Absolute(Uri mapUrl) =>
        mapUrl.IsAbsoluteUri ? mapUrl.OriginalString : new Uri(new Uri(Transport.Server + "/"), mapUrl).AbsoluteUri;
}
