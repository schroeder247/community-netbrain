// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Http;
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.Aam;

/// <summary>
/// Manages AAM, the Application Assurance Module (R12.1 and later): applications with the devices they run on, the paths
/// between their endpoints, paths added and deleted in batches by application name, and the report of how each path's last
/// verification went.
/// </summary>
public class NetBrainAamClient
{
    private const string Application = "/V3/AAM/Application";
    private const string Path = "/V3/AAM/Application/Path";

    private readonly NetBrainTransport? _transport;

    /// <summary>Initializes a client for a mock, which overrides the members it uses.</summary>
    protected NetBrainAamClient()
    {
    }

    internal NetBrainAamClient(NetBrainTransport transport) => _transport = transport;

    private protected NetBrainTransport Transport =>
        _transport ?? throw new InvalidOperationException("This client was made for a mock; override the members the test uses.");

    /// <summary>Answers an application by its id (<c>GET /V3/AAM/Application/{Id}</c>).</summary>
    /// <param name="id">The application's id.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The application.</returns>
    /// <exception cref="NetBrainNotFoundException">NetBrain answered no application.</exception>
    /// <exception cref="NetBrainApiException">NetBrain has no application with this id (791006, <see cref="NetBrainApiErrorKind.NotFound"/>), or refused.</exception>
    public virtual Task<NetBrainAamApplication> GetApplicationAsync(string id, CancellationToken cancellationToken = default) =>
        ApplicationAsync(NetBrainRequest.Get(Application + "/{id}").Route("id", Required(id, nameof(id))), "id '" + id + "'", cancellationToken);

    /// <summary>Answers an application by its id, or <see langword="null"/> when NetBrain has none (<c>GET /V3/AAM/Application/{Id}</c>).</summary>
    /// <param name="id">The application's id.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The application, or <see langword="null"/>.</returns>
    public virtual Task<NetBrainAamApplication?> FindApplicationAsync(string id, CancellationToken cancellationToken = default) =>
        NetBrainFind.OrNullAsync(GetApplicationAsync(id, cancellationToken));

    /// <summary>Answers an application by its name (<c>GET /V3/AAM/Application?application=</c>).</summary>
    /// <param name="name">The application's name.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The application.</returns>
    /// <remarks>
    /// Sent to <c>Application</c>, singular, as every release's examples send it; R12.1 to R12.3 name it <c>Applications</c>
    /// in the heading (docs/upstream-defects.md, NB-API-081).
    /// </remarks>
    /// <exception cref="NetBrainNotFoundException">NetBrain answered no application.</exception>
    /// <exception cref="NetBrainApiException">NetBrain has no application of this name (791006, <see cref="NetBrainApiErrorKind.NotFound"/>), or refused.</exception>
    public virtual Task<NetBrainAamApplication> GetApplicationByNameAsync(string name, CancellationToken cancellationToken = default) =>
        ApplicationAsync(NetBrainRequest.Get(Application).Query("application", Required(name, nameof(name))), "named '" + name + "'", cancellationToken);

    /// <summary>Answers an application by its name, or <see langword="null"/> when NetBrain has none (<c>GET /V3/AAM/Application?application=</c>).</summary>
    /// <param name="name">The application's name.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The application, or <see langword="null"/>.</returns>
    public virtual Task<NetBrainAamApplication?> FindApplicationByNameAsync(string name, CancellationToken cancellationToken = default) =>
        NetBrainFind.OrNullAsync(GetApplicationByNameAsync(name, cancellationToken));

    /// <summary>Creates an application (<c>POST /V3/AAM/Application</c>).</summary>
    /// <param name="application">The name, description and devices.</param>
    /// <param name="overwrite">Whether to update an application of that name, keeping its id; otherwise it is answered as it is.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The application, with its id.</returns>
    public virtual Task<NetBrainAamApplication> CreateApplicationAsync(NetBrainAamApplicationDefinition application, bool overwrite = false, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(application);
        return ApplicationAsync(NetBrainRequest.Post(Application).Body(Body(null, application, overwrite), AamJsonContext.Default.AamApplicationRequest), null, cancellationToken);
    }

    /// <summary>Updates an application (<c>PUT /V3/AAM/Application</c>); NetBrain refuses a name another application has.</summary>
    /// <param name="id">The application's id.</param>
    /// <param name="application">The name, description and devices.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The application.</returns>
    public virtual Task<NetBrainAamApplication> UpdateApplicationAsync(string id, NetBrainAamApplicationDefinition application, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(application);
        return ApplicationAsync(NetBrainRequest.Put(Application).Body(Body(Required(id, nameof(id)), application, null), AamJsonContext.Default.AamApplicationRequest), null, cancellationToken);
    }

    /// <summary>Deletes an application (<c>DELETE /V3/AAM/Application/{id}</c>).</summary>
    /// <param name="id">The application's id.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes when the application is deleted.</returns>
    public virtual Task DeleteApplicationAsync(string id, CancellationToken cancellationToken = default) =>
        Transport.SendAsync(NetBrainRequest.Delete(Application + "/{id}").Route("id", Required(id, nameof(id))), cancellationToken);

    /// <summary>Adds paths to an application (<c>POST /V3/AAM/Application/Path</c>).</summary>
    /// <param name="applicationId">The application's id.</param>
    /// <param name="paths">The paths.</param>
    /// <param name="overwrite">Whether to update paths of the same name; otherwise they are left as they are and only new ones added.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The paths NetBrain answers.</returns>
    public virtual Task<IReadOnlyList<NetBrainAamPath>> AddPathsAsync(string applicationId, IEnumerable<NetBrainAamPathDefinition> paths, bool overwrite = false, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(paths);
        List<NetBrainAamPathDefinition> list = [.. paths];
        if (list.Count == 0) throw new ArgumentException("Give at least one path.", nameof(paths));
        return Transport.SendAsync(NetBrainRequest.Post(Path).Body(new AamAddPathsRequest(Required(applicationId, nameof(applicationId)), list, overwrite), AamJsonContext.Default.AamAddPathsRequest),
            AamJsonContext.Default.AamPathsEnvelope, static reply => (IReadOnlyList<NetBrainAamPath>)(reply.Paths ?? (reply.Path is { } one ? [one] : [])), cancellationToken);
    }

    /// <summary>Answers an application path by its id (<c>GET /V3/AAM/Application/Path/{ID}</c>).</summary>
    /// <param name="id">The path's id.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The path.</returns>
    /// <exception cref="NetBrainNotFoundException">NetBrain answered no path.</exception>
    /// <exception cref="NetBrainApiException">NetBrain has no path with this id (791006, <see cref="NetBrainApiErrorKind.NotFound"/>), or refused.</exception>
    public virtual Task<NetBrainAamPath> GetPathAsync(string id, CancellationToken cancellationToken = default) =>
        PathAsync(NetBrainRequest.Get(Path + "/{id}").Route("id", Required(id, nameof(id))), "id '" + id + "'", cancellationToken);

    /// <summary>Answers an application path by its id, or <see langword="null"/> when NetBrain has none (<c>GET /V3/AAM/Application/Path/{ID}</c>).</summary>
    /// <param name="id">The path's id.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The path, or <see langword="null"/>.</returns>
    public virtual Task<NetBrainAamPath?> FindPathAsync(string id, CancellationToken cancellationToken = default) =>
        NetBrainFind.OrNullAsync(GetPathAsync(id, cancellationToken));

    /// <summary>Answers an application path by the application's and the path's names (<c>GET /V3/AAM/Application/Path?application=&amp;path=</c>).</summary>
    /// <param name="applicationName">The application's name.</param>
    /// <param name="pathName">The path's name.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The path.</returns>
    /// <exception cref="NetBrainNotFoundException">NetBrain answered no path.</exception>
    /// <exception cref="NetBrainApiException">NetBrain has no such application or path (791006, <see cref="NetBrainApiErrorKind.NotFound"/>), or refused.</exception>
    public virtual Task<NetBrainAamPath> GetPathByNameAsync(string applicationName, string pathName, CancellationToken cancellationToken = default) =>
        PathAsync(NetBrainRequest.Get(Path).Query("application", Required(applicationName, nameof(applicationName))).Query("path", Required(pathName, nameof(pathName))),
            "named '" + pathName + "' in application '" + applicationName + "'", cancellationToken);

    /// <summary>
    /// Answers an application path by the application's and the path's names, or <see langword="null"/> when NetBrain has
    /// none (<c>GET /V3/AAM/Application/Path?application=&amp;path=</c>).
    /// </summary>
    /// <param name="applicationName">The application's name.</param>
    /// <param name="pathName">The path's name.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The path, or <see langword="null"/>.</returns>
    public virtual Task<NetBrainAamPath?> FindPathByNameAsync(string applicationName, string pathName, CancellationToken cancellationToken = default) =>
        NetBrainFind.OrNullAsync(GetPathByNameAsync(applicationName, pathName, cancellationToken));

    /// <summary>Updates an application path (<c>PUT /V3/AAM/Application/Path</c>).</summary>
    /// <param name="id">The path's id.</param>
    /// <param name="path">The path's new name, endpoints and options.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The path.</returns>
    public virtual Task<NetBrainAamPath> UpdatePathAsync(string id, NetBrainAamPathDefinition path, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(path);
        AamPathUpdateRequest body = new(Required(id, nameof(id)), path.Name, path.Source, path.Destination, path.SourcePort, path.DestinationPort, path.ProtocolKeyword,
            path.RoutingScheme, path.Group, path.LiveUsesBaselineConfig, path.Options);
        return PathAsync(NetBrainRequest.Put(Path).Body(body, AamJsonContext.Default.AamPathUpdateRequest), null, cancellationToken);
    }

    /// <summary>Deletes an application path (<c>DELETE /V3/AAM/Application/Path/{id}</c>).</summary>
    /// <param name="id">The path's id.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes when the path is deleted.</returns>
    public virtual Task DeletePathAsync(string id, CancellationToken cancellationToken = default) =>
        Transport.SendAsync(NetBrainRequest.Delete(Path + "/{id}").Route("id", Required(id, nameof(id))), cancellationToken);

    /// <summary>Adds paths to applications named by name, in one call (<c>POST /V3/AAM/Batch/Add</c>); of duplicates only the first is kept.</summary>
    /// <param name="applications">Each application's name and paths.</param>
    /// <param name="overwrite">Whether to update paths of the same name.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The paths added, with their applications.</returns>
    public virtual Task<IReadOnlyList<NetBrainAamBatchPath>> AddPathsInBatchAsync(IEnumerable<NetBrainAamApplicationPaths> applications, bool overwrite = false, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(applications);
        List<AamBatchApplication> list = [.. applications.Select(a => new AamBatchApplication(Required(a.ApplicationName, nameof(applications)), a.Paths))];
        if (list.Count == 0) throw new ArgumentException("Give at least one application.", nameof(applications));
        return Transport.SendAsync(NetBrainRequest.Post("/V3/AAM/Batch/Add").Body(new AamBatchAddRequest(list, overwrite), AamJsonContext.Default.AamBatchAddRequest),
            AamJsonContext.Default.AamDataEnvelopeNetBrainAamBatchPath, static reply => (IReadOnlyList<NetBrainAamBatchPath>)(reply.Data ?? []), cancellationToken);
    }

    /// <summary>Deletes paths of applications named by name, in one call (<c>POST /V3/AAM/Batch/Delete</c>); every path of an application whose selection names none.</summary>
    /// <param name="selections">Each application's name and the paths to delete.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>What NetBrain deleted, by application.</returns>
    /// <remarks>The body is a bare list, as the examples send it (the table lists one object's fields; docs/upstream-defects.md, NB-API-081).</remarks>
    public virtual Task<IReadOnlyList<NetBrainAamPathSelection>> DeletePathsInBatchAsync(IEnumerable<NetBrainAamPathSelection> selections, CancellationToken cancellationToken = default)
    {
        List<AamSelection> list = Selections(selections, nameof(selections));
        if (list.Count == 0) throw new ArgumentException("Name at least one application.", nameof(selections));
        return Transport.SendAsync(NetBrainRequest.Post("/V3/AAM/Batch/Delete").Body(list, AamJsonContext.Default.ListAamSelection), AamJsonContext.Default.AamDataEnvelopeAamSelectionWire,
            static reply => (IReadOnlyList<NetBrainAamPathSelection>)[.. (reply.Data ?? []).Select(d => new NetBrainAamPathSelection { Application = d.Application ?? string.Empty, Paths = d.Paths ?? [] })], cancellationToken);
    }

    /// <summary>Answers the AAM report: each path's last verification (<c>POST /V3/AAM/Report</c>).</summary>
    /// <param name="selections">The applications and paths to report; every path in the domain when <see langword="null"/> or empty.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A row per matching path.</returns>
    public virtual Task<IReadOnlyList<NetBrainAamReportEntry>> GetReportAsync(IEnumerable<NetBrainAamPathSelection>? selections = null, CancellationToken cancellationToken = default) =>
        Transport.SendAsync(NetBrainRequest.Post("/V3/AAM/Report").Body(Selections(selections ?? [], nameof(selections)), AamJsonContext.Default.ListAamSelection),
            AamJsonContext.Default.AamDataEnvelopeNetBrainAamReportEntry, static reply => (IReadOnlyList<NetBrainAamReportEntry>)(reply.Data ?? []), cancellationToken);

    private static AamApplicationRequest Body(string? id, NetBrainAamApplicationDefinition application, bool? overwrite)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(application.Name, nameof(application));
        List<AamDeviceRequest> devices = [.. application.RelatedDevices.Select(d => new AamDeviceRequest(Required(d.DeviceName!, nameof(application)), d.Weight))];
        return new AamApplicationRequest(id, application.Name, application.Description, devices, overwrite);
    }

    private static List<AamSelection> Selections(IEnumerable<NetBrainAamPathSelection> selections, string parameter)
    {
        ArgumentNullException.ThrowIfNull(selections, parameter);
        return [.. selections.Select(s => new AamSelection(Required(s.Application, parameter), s.Paths.Count == 0 ? null : s.Paths))];
    }

    /// <summary>
    /// Sends a call that answers one application. A read names its <paramref name="key"/>, and a reply with neither an id
    /// nor a name is none; a write answers what NetBrain sent.
    /// </summary>
    private Task<NetBrainAamApplication> ApplicationAsync(NetBrainRequest request, string? key, CancellationToken cancellationToken) =>
        Transport.SendAsync(request, AamJsonContext.Default.AamApplicationEnvelope, reply => key is not null && reply.Id is null && reply.Name is null
            ? throw new NetBrainNotFoundException("NetBrain answered no AAM application " + key + ".")
            : reply.ToApplication(), cancellationToken);

    /// <summary>
    /// Sends a call that answers one path, as <c>path</c> or the first of <c>paths</c>. A read names its
    /// <paramref name="key"/>, and a reply with neither is none; a write answers an empty path then.
    /// </summary>
    private Task<NetBrainAamPath> PathAsync(NetBrainRequest request, string? key, CancellationToken cancellationToken) =>
        Transport.SendAsync(request, AamJsonContext.Default.AamPathsEnvelope, reply => reply.Path ?? reply.Paths?.FirstOrDefault()
            ?? (key is null ? new NetBrainAamPath() : throw new NetBrainNotFoundException("NetBrain answered no AAM path " + key + ".")), cancellationToken);

    private static string Required(string value, string parameter)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value, parameter);
        return value;
    }
}
