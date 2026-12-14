// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using Community.NetBrain.Devices;
using Community.NetBrain.Http;
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.Sites;

/// <summary>
/// Reads and changes NetBrain's site tree (Site Management); the same in every release family, and
/// <see cref="NetBrainR11SitesClient"/> adds what R11.1a added. Reads stand alone; every change is made inside a site
/// transaction (<see cref="BeginTransactionAsync(CancellationToken)"/>) and takes effect when it is committed.
/// </summary>
/// <remarks>
/// NetBrain's pages say each change "needs to be invoked in a site transaction" and refuse it otherwise (792100), so a
/// change asked for while this client has no open transaction is refused before it is sent. See
/// <see cref="NetBrainSiteTransaction"/> for how a transaction is kept alive and always ended.
/// </remarks>
public class NetBrainSitesClient
{
    private const string SitesPath = "/V1/CMDB/Sites";
    private const string SiteInfoPath = SitesPath + "/SiteInfo";
    private const string DevicesPath = SitesPath + "/Devices";
    private static readonly TimeSpan s_defaultHeartbeat = TimeSpan.FromSeconds(10);
    private static readonly TimeSpan s_netBrainTimeout = TimeSpan.FromSeconds(30);

    private readonly NetBrainTransport? _transport;
    private readonly Lock _gate = new();

    // The client's transaction, held weakly so that one its caller dropped can be collected (and stop its heartbeats).
    private WeakReference<NetBrainSiteTransaction>? _current;

    /// <summary>Initializes a client for a mock, which overrides the members it uses.</summary>
    protected NetBrainSitesClient()
    {
    }

    internal NetBrainSitesClient(NetBrainTransport transport) => _transport = transport;

    private protected NetBrainTransport Transport =>
        _transport ?? throw new InvalidOperationException("This client was made for a mock; override the members the test uses.");

    /// <summary>Gets a handle on the site at <paramref name="path"/>; no call is made until one of its methods is.</summary>
    /// <param name="path">The site's full path, such as <c>My Network/EMEA/Berlin</c>.</param>
    /// <returns>The handle.</returns>
    /// <exception cref="ArgumentException"><paramref name="path"/> is not a site path.</exception>
    public virtual NetBrainSiteClient this[string path]
    {
        get
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(path);
            return new NetBrainSiteClient(this, new NetBrainSitePath(path));
        }
    }

    /// <summary>Answers a site, or <see langword="null"/> when NetBrain has none by that path or id.</summary>
    /// <param name="site">The site.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The site, or <see langword="null"/>.</returns>
    public virtual Task<NetBrainSite?> FindAsync(NetBrainSiteSelector site, CancellationToken cancellationToken = default) =>
        NetBrainFind.OrNullAsync(GetAsync(site, cancellationToken));

    /// <summary>Answers a site (<c>GET /V1/CMDB/Sites/SiteInfo</c>); the only way to learn the root site's id.</summary>
    /// <param name="site">The site.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The site.</returns>
    /// <exception cref="NetBrainApiException">NetBrain has no such site (791006, <see cref="NetBrainApiErrorKind.NotFound"/>).</exception>
    /// <remarks>
    /// The page's table and its later sample give <c>siteInfo</c> as an object, its first sample as a list of one; both
    /// are read. The samples also carry <c>isContainer</c>, which the table leaves out (docs/upstream-defects.md,
    /// TABLE-VS-EXAMPLE-bbf0f4).
    /// </remarks>
    public virtual Task<NetBrainSite> GetAsync(NetBrainSiteSelector site, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(site);
        return Transport.SendAsync(WithSite(NetBrainRequest.Get(SiteInfoPath), site), SitesJsonContext.Default.SiteInfoEnvelope,
            static reply => ReadSite(SiteInfoOf(reply)), cancellationToken);
    }

    /// <summary>
    /// Answers the sites under a container site (<c>GET /V1/CMDB/Sites/ChildSites</c>): every descendant, not only the
    /// immediate children, each with the ids of its own children.
    /// </summary>
    /// <param name="site">The container site, such as the root, <c>My Network</c>.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The sites, as NetBrain lists them.</returns>
    /// <exception cref="NetBrainApiException">The site is a leaf, or does not exist.</exception>
    /// <remarks>
    /// The page calls them child sites, but describes and shows every descendant; its sample also lists the site asked
    /// about. The sample's <c>siteType</c> is not in the table, and the table's <c>children</c> is missing from a leaf's
    /// entry (docs/upstream-defects.md, TABLE-VS-EXAMPLE-358d3c, TABLE-VS-EXAMPLE-0af68b); both are read when present.
    /// </remarks>
    public virtual Task<IReadOnlyList<NetBrainSite>> GetChildSitesAsync(NetBrainSiteSelector site, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(site);
        return Transport.SendAsync(WithSite(NetBrainRequest.Get(SitesPath + "/ChildSites"), site), SitesJsonContext.Default.ChildSitesEnvelope,
            static reply => (IReadOnlyList<NetBrainSite>)(reply.Sites ?? []), cancellationToken);
    }

    /// <summary>Answers the devices of a leaf site (<c>GET /V1/CMDB/Sites/Devices</c>): id, hostname, management address and type.</summary>
    /// <param name="site">The leaf site; NetBrain refuses the root and container sites.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The devices.</returns>
    /// <remarks>
    /// The page's heading names <c>GET /V1/CMDB/Sites</c> up to R12.3, its address line and examples
    /// <c>/V1/CMDB/Sites/Devices</c>; this follows the examples, as R12.3a's heading does (docs/upstream-defects.md,
    /// HEADING-URL-452862).
    /// </remarks>
    public virtual Task<IReadOnlyList<NetBrainDevice>> GetDevicesAsync(NetBrainSiteSelector site, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(site);
        return Transport.SendAsync(WithSite(NetBrainRequest.Get(DevicesPath), site), NetBrainJsonContext.Default.DevicesEnvelope,
            static reply => (IReadOnlyList<NetBrainDevice>)[.. (reply.Devices ?? []).Select(d => d.ToDevice())], cancellationToken);
    }

    /// <summary>
    /// Opens a site transaction (<c>POST /V1/CMDB/Sites/Transactions</c>), inside which this client's changes are made,
    /// with a heartbeat every 10 seconds. Use it with <c>await using</c>, and commit it: disposing it ends it either way
    /// (see <see cref="NetBrainSiteTransaction"/>).
    /// </summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The open transaction.</returns>
    /// <exception cref="InvalidOperationException">This client already has an open site transaction: NetBrain keeps one per session.</exception>
    public virtual Task<NetBrainSiteTransaction> BeginTransactionAsync(CancellationToken cancellationToken) =>
        BeginTransactionAsync(null, cancellationToken);

    /// <summary>
    /// Opens a site transaction (<c>POST /V1/CMDB/Sites/Transactions</c>), inside which this client's changes are made.
    /// Use it with <c>await using</c>, and commit it: disposing it ends it either way (see <see cref="NetBrainSiteTransaction"/>).
    /// </summary>
    /// <param name="heartbeatInterval">
    /// How often the transaction tells NetBrain it is in use, under NetBrain's 30-second limit; 10 seconds when
    /// <see langword="null"/>, none with <see cref="Timeout.InfiniteTimeSpan"/> (then call
    /// <see cref="NetBrainSiteTransaction.HeartbeatAsync"/> yourself).
    /// </param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The open transaction.</returns>
    /// <exception cref="InvalidOperationException">This client already has an open site transaction: NetBrain keeps one per session.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The interval is not between zero and 30 seconds.</exception>
    public virtual async Task<NetBrainSiteTransaction> BeginTransactionAsync(TimeSpan? heartbeatInterval = null, CancellationToken cancellationToken = default)
    {
        TimeSpan interval = heartbeatInterval ?? s_defaultHeartbeat;
        if (interval != Timeout.InfiniteTimeSpan)
        {
            ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(interval, TimeSpan.Zero, nameof(heartbeatInterval));
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(interval, s_netBrainTimeout, nameof(heartbeatInterval));
        }
        NetBrainSiteTransaction transaction = new(Transport);
        NetBrainSiteTransaction? previous;
        lock (_gate)
        {
            previous = Current();
            if (previous is { IsOpen: true })
                throw new InvalidOperationException("This client already has an open site transaction, and NetBrain keeps one per session: commit or dispose it first.");
            _current = new WeakReference<NetBrainSiteTransaction>(transaction);
        }
        try
        {
            // The previous transaction's DELETE must reach NetBrain before this POST, or it would end this one.
            if (previous is not null) await previous.Ended.ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
            await Transport.SendAsync(NetBrainRequest.Post(NetBrainSiteTransaction.TransactionsPath), cancellationToken).ConfigureAwait(false);
        }
        catch
        {
            transaction.Abandon();
            throw;
        }
        transaction.Start(interval);
        return transaction;
    }

    /// <summary>
    /// Creates sites by full path (<c>POST /V1/CMDB/Sites</c>), in an open transaction. A site whose parent does not
    /// exist gets that parent created as a container site.
    /// </summary>
    /// <param name="sites">The sites.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    /// <exception cref="InvalidOperationException">This client has no open site transaction.</exception>
    /// <remarks>The page's sample writes <c>isContainer</c> as the text "True"; its table and its full example send a Boolean, as this does.</remarks>
    public virtual Task CreateAsync(IReadOnlyList<NetBrainSiteDefinition> sites, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(sites);
        if (sites.Count == 0) throw new ArgumentException("Give at least one site.", nameof(sites));
        RequireTransaction();
        return Transport.SendAsync(NetBrainRequest.Post(SitesPath).Body(new CreateSitesRequest(sites), SitesJsonContext.Default.CreateSitesRequest), cancellationToken);
    }

    /// <summary>Creates a leaf site, which holds devices (<c>POST /V1/CMDB/Sites/Leaf</c>), in an open transaction; its parent must exist.</summary>
    /// <param name="sitePath">The new site's full path, such as <c>My Network/EMEA/Berlin</c>.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    /// <exception cref="InvalidOperationException">This client has no open site transaction.</exception>
    /// <remarks>The page's first line says it creates a container site, copied from the parent-site page; its title, address and examples create a leaf.</remarks>
    public virtual Task CreateLeafAsync(NetBrainSitePath sitePath, CancellationToken cancellationToken = default) =>
        CreateOneAsync(SitesPath + "/Leaf", sitePath, cancellationToken);

    /// <summary>Creates a container site, which holds other sites (<c>POST /V1/CMDB/Sites/Parent</c>), in an open transaction; its parent must exist.</summary>
    /// <param name="sitePath">The new site's full path, such as <c>My Network/EMEA</c>.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion; NetBrain answers success for a path that already exists.</returns>
    /// <exception cref="InvalidOperationException">This client has no open site transaction.</exception>
    public virtual Task CreateContainerAsync(NetBrainSitePath sitePath, CancellationToken cancellationToken = default) =>
        CreateOneAsync(SitesPath + "/Parent", sitePath, cancellationToken);

    /// <summary>Deletes a site, and every site under it (<c>DELETE /V1/CMDB/Sites</c>), in an open transaction.</summary>
    /// <param name="site">The site.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    /// <exception cref="InvalidOperationException">This client has no open site transaction.</exception>
    public virtual Task DeleteAsync(NetBrainSiteSelector site, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(site);
        RequireTransaction();
        return Transport.SendAsync(WithSite(NetBrainRequest.Delete(SitesPath), site), cancellationToken);
    }

    /// <summary>
    /// Adds devices to a leaf site (<c>POST /V1/CMDB/Sites/Devices</c>), in an open transaction; NetBrain marks them as
    /// added by hand, and ignores hostnames it does not know.
    /// </summary>
    /// <param name="site">The leaf site.</param>
    /// <param name="hostnames">The devices' hostnames.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    /// <exception cref="InvalidOperationException">This client has no open site transaction.</exception>
    /// <remarks>
    /// The page's table names the site's id <c>sitesId</c> and its samples write <c>Devices</c>; its samples and cURL
    /// call send <c>siteId</c> and <c>devices</c>, as this does (R11.1b and later call <c>sitesId</c> a misspelling on the
    /// dynamic search page).
    /// </remarks>
    public virtual Task AddDevicesAsync(NetBrainSiteSelector site, IReadOnlyList<string> hostnames, CancellationToken cancellationToken = default) =>
        SendDevicesAsync(HttpMethod.Post, site, hostnames, allowNone: false, cancellationToken);

    /// <summary>
    /// Removes devices from a site (<c>DELETE /V1/CMDB/Sites/Devices</c>), in an open transaction; NetBrain marks them
    /// as unassigned.
    /// </summary>
    /// <param name="site">The site.</param>
    /// <param name="hostnames">The devices' hostnames.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    /// <exception cref="InvalidOperationException">This client has no open site transaction.</exception>
    /// <remarks>
    /// The page's heading and table give the site and the devices as query parameters and say there is no body, but its
    /// full example and cURL call send them as a JSON body; this follows the examples (docs/upstream-defects.md, NB-API-034).
    /// </remarks>
    public virtual Task RemoveDevicesAsync(NetBrainSiteSelector site, IReadOnlyList<string> hostnames, CancellationToken cancellationToken = default) =>
        SendDevicesAsync(HttpMethod.Delete, site, hostnames, allowNone: false, cancellationToken);

    /// <summary>
    /// Replaces a leaf site's devices (<c>PUT /V1/CMDB/Sites/Devices</c>), in an open transaction: removes every device
    /// it has and adds these; an empty list leaves it without devices.
    /// </summary>
    /// <param name="site">The leaf site.</param>
    /// <param name="hostnames">The devices' hostnames.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    /// <exception cref="InvalidOperationException">This client has no open site transaction.</exception>
    /// <remarks>The field names follow the samples, as for <see cref="AddDevicesAsync"/>.</remarks>
    public virtual Task ReplaceDevicesAsync(NetBrainSiteSelector site, IReadOnlyList<string> hostnames, CancellationToken cancellationToken = default) =>
        SendDevicesAsync(HttpMethod.Put, site, hostnames, allowNone: true, cancellationToken);

    /// <summary>Refuses a change while this client has no open site transaction, as NetBrain would (792100).</summary>
    private protected void RequireTransaction()
    {
        lock (_gate)
        {
            if (Current() is { IsOpen: true }) return;
        }
        throw new InvalidOperationException("NetBrain makes site changes only inside a site transaction: begin one with BeginTransactionAsync, make the changes, then commit it.");
    }

    /// <summary>Adds the site to a request's query, as <c>sitePath</c> or <c>siteId</c>.</summary>
    private protected static NetBrainRequest WithSite(NetBrainRequest request, NetBrainSiteSelector site) =>
        request.Query("sitePath", site.Path?.ToString()).Query("siteId", site.Id);

    /// <summary>Answers the reply's site, written as an object or as a list of one.</summary>
    private protected static JsonElement SiteInfoOf(SiteInfoEnvelope reply) => reply.SiteInfo switch
    {
        { ValueKind: JsonValueKind.Object } site => site,
        { ValueKind: JsonValueKind.Array } list when list.GetArrayLength() > 0 && list[0].ValueKind == JsonValueKind.Object => list[0],
        _ => throw new InvalidDataException("NetBrain answered the site query without the site (siteInfo)."),
    };

    /// <summary>Reads a site from the reply's <c>siteInfo</c>.</summary>
    private protected static NetBrainSite ReadSite(JsonElement siteInfo) =>
        siteInfo.Deserialize(SitesJsonContext.Default.NetBrainSite) ?? throw new InvalidDataException("NetBrain answered the site query with an empty site.");

    private NetBrainSiteTransaction? Current() => _current is not null && _current.TryGetTarget(out NetBrainSiteTransaction? current) ? current : null;

    private Task CreateOneAsync(string path, NetBrainSitePath sitePath, CancellationToken cancellationToken)
    {
        if (sitePath.IsEmpty) throw new ArgumentException("The empty path names no site.", nameof(sitePath));
        RequireTransaction();
        return Transport.SendAsync(NetBrainRequest.Post(path).Body(new SitePathRequest(sitePath.ToString()), SitesJsonContext.Default.SitePathRequest), cancellationToken);
    }

    private Task SendDevicesAsync(HttpMethod method, NetBrainSiteSelector site, IReadOnlyList<string> hostnames, bool allowNone, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(site);
        ArgumentNullException.ThrowIfNull(hostnames);
        if (!allowNone && hostnames.Count == 0) throw new ArgumentException("Name at least one device.", nameof(hostnames));
        RequireTransaction();
        NetBrainRequest request = new NetBrainRequest(method, DevicesPath)
            .Body(new SiteDevicesRequest(site.Id, site.Path?.ToString(), hostnames), SitesJsonContext.Default.SiteDevicesRequest);
        return Transport.SendAsync(request, cancellationToken);
    }
}
