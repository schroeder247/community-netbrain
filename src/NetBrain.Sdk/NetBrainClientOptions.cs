// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain;

/// <summary>Represents how a <see cref="NetBrainClient"/> reaches and signs in to one NetBrain server.</summary>
public sealed class NetBrainClientOptions
{
    /// <summary>Gets or sets the server, such as <c>https://netbrain.example.com</c>; a path up to <c>/ServicesAPI</c> is accepted too.</summary>
    public Uri? Endpoint { get; set; }

    /// <summary>Gets or sets how the client signs in.</summary>
    public NetBrainCredential? Credential { get; set; }

    /// <summary>
    /// Gets or sets the release family to talk to; <see langword="null"/> (the default) asks the server
    /// (<c>GET /V1/System/ProductVersion</c>) on first need.
    /// </summary>
    public NetBrainServiceVersion? ServiceVersion { get; set; }

    /// <summary>Gets or sets the id of the tenant to work in after sign-in; wins over <see cref="TenantName"/>.</summary>
    public string? TenantId { get; set; }

    /// <summary>Gets or sets the name of the tenant to work in after sign-in.</summary>
    public string? TenantName { get; set; }

    /// <summary>Gets or sets the id of the domain to work in; wins over <see cref="DomainName"/>.</summary>
    public string? DomainId { get; set; }

    /// <summary>Gets or sets the name of the domain to work in.</summary>
    public string? DomainName { get; set; }

    /// <summary>
    /// Gets or sets whether the server's TLS certificate is accepted without validation. Off by default; for a lab
    /// server with a self-signed certificate only, since it lets anyone on the path read the credential.
    /// </summary>
    public bool SkipCertificateCheck { get; set; }

    /// <summary>Gets or sets whether a credential may be sent over plain <c>http</c> to a host that is not this machine.</summary>
    public bool AllowUnencryptedCredentials { get; set; }

    /// <summary>Gets or sets how long one attempt at a request may take. The default is 100 seconds.</summary>
    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(100);

    /// <summary>Gets or sets how often a read (GET) that failed transiently is tried again. The default is 3.</summary>
    public int MaxRetries { get; set; } = 3;

    /// <summary>
    /// Gets or sets whether a call the server's release does not document is refused before it is sent
    /// (<see cref="NetBrainApiErrorKind.NotSupported"/>); <see langword="true"/> by default. The release is the one the
    /// server reports; with a pinned <see cref="ServiceVersion"/> only the family is checked, by <c>SendAsync</c>.
    /// </summary>
    public bool CheckRelease { get; set; } = true;

    /// <summary>Gets or sets a name appended to the User-Agent header, so the server's logs say which tool called.</summary>
    public string? ApplicationName { get; set; }
}
