// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Sites;

/// <summary>
/// Names one site, by its full path or by its id: every Site Management call that takes a site takes exactly one of
/// the two.
/// </summary>
/// <remarks>
/// NetBrain's pages mark <c>sitePath</c> and <c>siteId</c> with <c>^</c>, which its other pages define as "optional";
/// here it means one of the two is required, so a call is modelled with one required selector rather than two optional
/// strings (docs/upstream-defects.md, NB-API-032). Where NetBrain is given both, it uses the id.
/// </remarks>
public sealed record NetBrainSiteSelector
{
    private NetBrainSiteSelector(NetBrainSitePath? path, string? id)
    {
        Path = path;
        Id = id;
    }

    /// <summary>Gets the site's full path, such as <c>My Network/EMEA/Berlin</c>, or <see langword="null"/> when named by id.</summary>
    public NetBrainSitePath? Path { get; }

    /// <summary>Gets the site's id, or <see langword="null"/> when named by path.</summary>
    public string? Id { get; }

    /// <summary>Names a site by its full path.</summary>
    /// <param name="path">The full path from the root, such as <c>My Network/EMEA/Berlin</c>.</param>
    /// <returns>The selector.</returns>
    /// <exception cref="ArgumentException"><paramref name="path"/> is not a site path.</exception>
    public static NetBrainSiteSelector ByPath(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        return ByPath(new NetBrainSitePath(path));
    }

    /// <summary>Names a site by its full path.</summary>
    /// <param name="path">The full path from the root.</param>
    /// <returns>The selector.</returns>
    /// <exception cref="ArgumentException"><paramref name="path"/> is the empty path.</exception>
    public static NetBrainSiteSelector ByPath(NetBrainSitePath path)
    {
        if (path.IsEmpty) throw new ArgumentException("The empty path names no site.", nameof(path));
        return new NetBrainSiteSelector(path, null);
    }

    /// <summary>Names a site by its id (<see cref="NetBrainSite.Id"/>).</summary>
    /// <param name="id">The site's id.</param>
    /// <returns>The selector.</returns>
    public static NetBrainSiteSelector ById(string id)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        return new NetBrainSiteSelector(null, id);
    }

    /// <summary>Answers the path or the id, whichever names the site.</summary>
    /// <returns>The path or the id.</returns>
    public override string ToString() => Path?.ToString() ?? Id ?? string.Empty;
}
