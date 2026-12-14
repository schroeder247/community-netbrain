// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using Community.NetBrain.Http;
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.Sites;

/// <summary>
/// The site calls of R11 and later: the core's, with a site's properties (read and written) and a leaf site's dynamic
/// search. R12 and R13 document them unchanged.
/// </summary>
/// <remarks>
/// NetBrain documents these from R11.1a (reading properties from R10, a release of the 8.x family whose pinned
/// documentation, 8.03, lacks it). A server on R10.1 to R11.1 is served by the R11 family too, and lacks them.
/// </remarks>
public class NetBrainR11SitesClient : NetBrainSitesClient
{
    private const string SiteInfoPath = "/V1/CMDB/Sites/SiteInfo";

    /// <summary>Initializes a client for a mock, which overrides the members it uses.</summary>
    protected NetBrainR11SitesClient()
    {
    }

    internal NetBrainR11SitesClient(NetBrainTransport transport)
        : base(transport)
    {
    }

    /// <summary>Answers a site's properties (<c>GET /V1/CMDB/Sites/SiteInfo</c> with <c>property=true</c>).</summary>
    /// <param name="site">The site.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The properties, with the path and id of their site.</returns>
    /// <exception cref="InvalidDataException">NetBrain answered without the properties.</exception>
    /// <remarks>
    /// Two pages of one release document this address (Get Site Info and Get Site Properties; docs/upstream-defects.md,
    /// DUPLICATES-48ff3e); the second adds <c>property</c>. Its first sample's <c>customizedInfo</c> is not valid JSON;
    /// its reply sample and the update page's example write an object, as this reads it.
    /// </remarks>
    public virtual Task<NetBrainSiteProperties> GetPropertiesAsync(NetBrainSiteSelector site, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(site);
        NetBrainRequest request = WithSite(NetBrainRequest.Get(SiteInfoPath), site).Query("property", true);
        return Transport.SendAsync(request, SitesJsonContext.Default.SiteInfoEnvelope, static reply =>
        {
            JsonElement siteInfo = SiteInfoOf(reply);
            NetBrainSite owner = ReadSite(siteInfo);
            foreach (JsonProperty field in siteInfo.EnumerateObject())
            {
                if (!string.Equals(field.Name, "properties", StringComparison.OrdinalIgnoreCase) || field.Value.ValueKind != JsonValueKind.Object) continue;
                NetBrainSiteProperties properties = field.Value.Deserialize(SitesJsonContext.Default.NetBrainSiteProperties)
                    ?? throw new InvalidDataException("NetBrain answered the site's properties as null.");
                return properties with { SitePath = owner.Path, SiteId = owner.Id };
            }
            throw new InvalidDataException("NetBrain answered the site '" + owner.Path + "' without its properties.");
        }, cancellationToken);
    }

    /// <summary>
    /// Sets a site's properties (<c>PUT /V1/CMDB/Sites/SiteInfo</c>): every writable one in <paramref name="properties"/>
    /// that is not <see langword="null"/>. <see cref="NetBrainSiteProperties.Name"/>, <see cref="NetBrainSiteProperties.DeviceCount"/>
    /// and the site path and id in <paramref name="properties"/> are not sent; <paramref name="site"/> names the site.
    /// </summary>
    /// <param name="site">The site.</param>
    /// <param name="properties">The properties; read them first and change them with <c>with</c> to keep the others as they are.</param>
    /// <param name="category">
    /// Whether the site is a <see cref="NetBrainSiteType.Container"/> or a <see cref="NetBrainSiteType.Leaf"/>
    /// (<c>siteCategory</c>), needed only when a container and a leaf share the path; <see langword="null"/> otherwise.
    /// </param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    /// <remarks>
    /// The page's request sample shows a dynamic search filter instead of properties (copied from the dynamic search
    /// page); this follows its table and its full example. The page does not say whether the call needs a site
    /// transaction, so none is required here; the module's Set-NBSiteProperty makes it inside one. What NetBrain does
    /// with a property left out of the body is not documented either.
    /// </remarks>
    public virtual Task SetPropertiesAsync(NetBrainSiteSelector site, NetBrainSiteProperties properties, NetBrainSiteType? category = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(site);
        ArgumentNullException.ThrowIfNull(properties);
        int? siteCategory = category switch
        {
            null => null,
            NetBrainSiteType.Container or NetBrainSiteType.Leaf => (int)category,
            _ => throw new ArgumentOutOfRangeException(nameof(category), category, "A site's category is Container or Leaf."),
        };
        NetBrainRequest request = NetBrainRequest.Put(SiteInfoPath).Body(
            new UpdateSiteInfoRequest(site.Id, site.Path?.ToString(), siteCategory, SitePropertiesWire.From(properties)), SitesJsonContext.Default.UpdateSiteInfoRequest);
        return Transport.SendAsync(request, cancellationToken);
    }

    /// <summary>
    /// Sets a leaf site's dynamic search criteria (<c>PUT /V1/CMDB/Sites/Leaf/DynamicSearch</c>), in an open
    /// transaction, replacing any it had. The matching devices join the site when it is rebuilt: commit with
    /// <c>rebuildSite</c>.
    /// </summary>
    /// <param name="site">The leaf site; NetBrain refuses a container and the root.</param>
    /// <param name="search">The criteria.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    /// <exception cref="InvalidOperationException">This client has no open site transaction.</exception>
    /// <remarks>
    /// R11.1a's page names the site's id <c>sitesId</c> and types <c>filter</c> as a string; R11.1b and later name it
    /// <c>siteId</c> and refuse a string filter (791009), so this sends <c>siteId</c> and the filter as an object.
    /// </remarks>
    public virtual Task SetDynamicSearchAsync(NetBrainSiteSelector site, NetBrainSiteDynamicSearch search, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(site);
        ArgumentNullException.ThrowIfNull(search);
        ArgumentException.ThrowIfNullOrWhiteSpace(search.Expression, nameof(search));
        ArgumentNullException.ThrowIfNull(search.Conditions, nameof(search));
        if (search.Conditions.Count == 0 || search.Conditions.Any(c => c is null || string.IsNullOrWhiteSpace(c.Schema)))
            throw new ArgumentException("Give at least one condition, each naming its schema.", nameof(search));
        RequireTransaction();
        NetBrainRequest request = NetBrainRequest.Put("/V1/CMDB/Sites/Leaf/DynamicSearch")
            .Body(new DynamicSearchRequest(site.Id, site.Path?.ToString(), search), SitesJsonContext.Default.DynamicSearchRequest);
        return Transport.SendAsync(request, cancellationToken);
    }
}
