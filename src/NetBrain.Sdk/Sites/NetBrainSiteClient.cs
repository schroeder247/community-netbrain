// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Devices;

namespace Community.NetBrain.Sites;

/// <summary>
/// One site, named by its path: what <see cref="NetBrainSitesClient"/>'s indexer answers, without a call (ADR 0009 §6).
/// Each method is the sites client's method for this site.
/// </summary>
/// <example>
/// <code>
/// NetBrainSiteClient berlin = netbrain.Sites["My Network/EMEA/Berlin"];
/// IReadOnlyList&lt;NetBrainDevice&gt; devices = await berlin.GetDevicesAsync();
/// </code>
/// </example>
public class NetBrainSiteClient
{
    private readonly NetBrainSitesClient? _sites;

    /// <summary>Initializes a handle for a mock, which overrides the members it uses.</summary>
    protected NetBrainSiteClient()
    {
    }

    internal NetBrainSiteClient(NetBrainSitesClient sites, NetBrainSitePath path)
    {
        _sites = sites;
        Path = path;
    }

    /// <summary>Gets the site's path.</summary>
    public virtual NetBrainSitePath Path { get; }

    private NetBrainSitesClient Sites =>
        _sites ?? throw new InvalidOperationException("This handle was made for a mock; override the members the test uses.");

    private NetBrainSiteSelector Selector => NetBrainSiteSelector.ByPath(Path);

    /// <summary>Answers the site.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The site.</returns>
    /// <exception cref="NetBrainApiException">NetBrain has no site at this path (<see cref="NetBrainApiErrorKind.NotFound"/>), or refused.</exception>
    public virtual Task<NetBrainSite> GetAsync(CancellationToken cancellationToken = default) => Sites.GetAsync(Selector, cancellationToken);

    /// <summary>Answers the site, or <see langword="null"/> when NetBrain has none at this path.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The site, or <see langword="null"/>.</returns>
    public virtual Task<NetBrainSite?> FindAsync(CancellationToken cancellationToken = default) => Sites.FindAsync(Selector, cancellationToken);

    /// <summary>Answers the sites directly below this one.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The child sites.</returns>
    public virtual Task<IReadOnlyList<NetBrainSite>> GetChildSitesAsync(CancellationToken cancellationToken = default) => Sites.GetChildSitesAsync(Selector, cancellationToken);

    /// <summary>Answers the devices in this site.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The devices.</returns>
    public virtual Task<IReadOnlyList<NetBrainDevice>> GetDevicesAsync(CancellationToken cancellationToken = default) => Sites.GetDevicesAsync(Selector, cancellationToken);

    /// <summary>Creates this site as a leaf, which holds devices; needs the open site transaction.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes when NetBrain has created it.</returns>
    public virtual Task CreateLeafAsync(CancellationToken cancellationToken = default) => Sites.CreateLeafAsync(Path, cancellationToken);

    /// <summary>Creates this site as a container, which holds other sites; needs the open site transaction.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes when NetBrain has created it.</returns>
    public virtual Task CreateContainerAsync(CancellationToken cancellationToken = default) => Sites.CreateContainerAsync(Path, cancellationToken);

    /// <summary>Deletes this site; needs the open site transaction.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes when NetBrain has deleted it.</returns>
    public virtual Task DeleteAsync(CancellationToken cancellationToken = default) => Sites.DeleteAsync(Selector, cancellationToken);

    /// <summary>Adds devices to this leaf site; needs the open site transaction.</summary>
    /// <param name="hostnames">The devices.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes when NetBrain has added them.</returns>
    public virtual Task AddDevicesAsync(IReadOnlyList<string> hostnames, CancellationToken cancellationToken = default) => Sites.AddDevicesAsync(Selector, hostnames, cancellationToken);

    /// <summary>Removes devices from this leaf site; needs the open site transaction.</summary>
    /// <param name="hostnames">The devices.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes when NetBrain has removed them.</returns>
    public virtual Task RemoveDevicesAsync(IReadOnlyList<string> hostnames, CancellationToken cancellationToken = default) => Sites.RemoveDevicesAsync(Selector, hostnames, cancellationToken);

    /// <summary>Replaces this leaf site's devices; needs the open site transaction.</summary>
    /// <param name="hostnames">The devices it is to hold, or none.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes when NetBrain has replaced them.</returns>
    public virtual Task ReplaceDevicesAsync(IReadOnlyList<string> hostnames, CancellationToken cancellationToken = default) => Sites.ReplaceDevicesAsync(Selector, hostnames, cancellationToken);

    /// <summary>Answers the path.</summary>
    /// <returns>The path.</returns>
    public override string ToString() => Path.ToString();
}
