// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Catalog;
using Community.NetBrain.Http;
using Community.NetBrain.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Community.NetBrain;

/// <summary>
/// A client for one NetBrain server: build it with <see cref="CreateBuilder"/>, then ask it for the service of the
/// server's release family (<see cref="GetServiceAsync(CancellationToken)"/>) or for a family's service by type
/// (<see cref="GetServiceAsync{TService}(CancellationToken)"/>). One client is meant to live as long as its server is in
/// use, and is safe to share between threads.
/// </summary>
/// <example>
/// <code>
/// await using NetBrainClient client = NetBrainClient.CreateBuilder()
///     .WithEndpoint("https://netbrain.example.com")
///     .WithLogin(userName, password)
///     .WithDomain("Initial Tenant", "Production")
///     .Build();
/// NetBrainService netbrain = await client.GetServiceAsync();
/// await foreach (NetBrainDevice device in netbrain.Devices.EnumerateAsync(d =&gt; d.Vendor == "Cisco"))
///     Console.WriteLine(device.Hostname);
/// </code>
/// </example>
public class NetBrainClient : IDisposable, IAsyncDisposable
{
    private readonly ServiceProvider? _provider;
    private readonly bool _containerOwned;
    private bool _releasing;
    private readonly NetBrainTransport? _transport;
    private readonly NetBrainServiceVersion? _pinned;
    private readonly Uri? _endpoint;
    private readonly Lock _gate = new();
    private Task<NetBrainService>? _service;
    private bool _disposed;

    /// <summary>Initializes a client for a mock, which overrides the members it uses.</summary>
    protected NetBrainClient()
    {
    }

    internal NetBrainClient(ServiceProvider? ownedProvider, NetBrainTransport transport, NetBrainClientOptions options, bool containerOwned)
    {
        _provider = ownedProvider;
        _containerOwned = containerOwned;
        _transport = transport;
        _pinned = options.ServiceVersion;
        _endpoint = options.Endpoint;
    }

    /// <summary>Gets the server this client talks to.</summary>
    public virtual Uri Endpoint => _endpoint ?? throw new InvalidOperationException("This client was made for a mock.");

    /// <summary>Gets the catalog of every endpoint NetBrain documents, release by release.</summary>
    public static NetBrainEndpointCatalog Catalog => NetBrainEndpointCatalog.Default;

    /// <summary>Gets whether a caller's dispose leaves this client running: the container that made it ends it.</summary>
    private bool Kept => _containerOwned && !_releasing;

    private NetBrainTransport Transport => _transport ?? throw new InvalidOperationException("This client was made for a mock; override the members the test uses.");

    /// <summary>Creates a builder for a client.</summary>
    /// <returns>The builder.</returns>
    public static NetBrainClientBuilder CreateBuilder() => new();

    /// <summary>
    /// Answers the service of the server's release family: the one the builder pinned, or the one the server reports
    /// (asked once, on first need).
    /// </summary>
    /// <param name="cancellationToken">Cancels the wait.</param>
    /// <returns>The service; its runtime type is the family's (<see cref="NetBrainR13Service"/> on an R13 server).</returns>
    public virtual Task<NetBrainService> GetServiceAsync(CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        Task<NetBrainService> service;
        // A cached task rather than a Lazy<Task>: a detection that failed or was cancelled is asked again on next need.
        lock (_gate)
        {
            if (_service is null || _service.IsFaulted || _service.IsCanceled) _service = ResolveAsync();
            service = _service;
        }
        return service.WaitAsync(cancellationToken);
    }

    /// <summary>
    /// Answers the service <typeparamref name="TService"/>, when the server's release family offers it: an R13 server
    /// answers <see cref="NetBrainR12Service"/> too, since R13 documents every R12 endpoint.
    /// </summary>
    /// <typeparam name="TService">The service, such as <see cref="NetBrainR12Service"/>.</typeparam>
    /// <param name="cancellationToken">Cancels the wait.</param>
    /// <returns>The service.</returns>
    /// <exception cref="NetBrainVersionException">The server's family is older than <typeparamref name="TService"/>'s.</exception>
    public virtual async Task<TService> GetServiceAsync<TService>(CancellationToken cancellationToken = default)
        where TService : NetBrainService
    {
        NetBrainService service = await GetServiceAsync(cancellationToken).ConfigureAwait(false);
        return service as TService ?? throw new NetBrainVersionException(
            Endpoint.GetLeftPart(UriPartial.Authority) + " is served by " + service.GetType().Name + " (the " + service.Version
            + " family), which does not offer " + typeof(TService).Name + ".");
    }

    /// <summary>Answers the release the server reports.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The version.</returns>
    public virtual Task<NetBrainProductVersion> GetProductVersionAsync(CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        return NetBrainService.ProductVersionAsync(Transport, cancellationToken);
    }

    /// <summary>
    /// Changes the tenant and domain this client works in to those named <paramref name="tenantName"/> and
    /// <paramref name="domainName"/>, now and after every later sign-in (NetBrain keeps the working domain per session),
    /// as <c>WithDomain</c> does when the client is built. The names are looked up once; an id given in their place is
    /// matched first.
    /// </summary>
    /// <param name="tenantName">The tenant's name, in any case.</param>
    /// <param name="domainName">The domain's name, or <see langword="null"/> for the tenant alone.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    /// <exception cref="NetBrainNotFoundException">The user can reach no tenant, or the tenant has no domain, of that name.</exception>
    public virtual Task SetWorkingDomainAsync(string tenantName, string? domainName = null, CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        return Transport.SetWorkingDomainAsync(tenantName, domainName, byName: true, cancellationToken);
    }

    /// <summary>
    /// Changes the tenant and domain this client works in to those whose ids are given, now and after every later
    /// sign-in, as <c>WithDomainId</c> does when the client is built; nothing is looked up.
    /// </summary>
    /// <param name="tenantId">The tenant's id.</param>
    /// <param name="domainId">The domain's id, or <see langword="null"/> for the tenant alone.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    public virtual Task SetWorkingDomainIdAsync(string tenantId, string? domainId = null, CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        return Transport.SetWorkingDomainAsync(tenantId, domainId, byName: false, cancellationToken);
    }

    /// <summary>
    /// Ends the NetBrain session of a login credential now (<c>DELETE /V1/Session</c>), so it does not wait for the
    /// server's idle timeout. The client stays usable: its next call signs in again.
    /// </summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion; a failure to sign out is logged, not thrown.</returns>
    public virtual Task SignOutAsync(CancellationToken cancellationToken = default) =>
        _transport is null || _disposed ? Task.CompletedTask : _transport.SignOutAsync(cancellationToken);

    /// <summary>Signs out (see <see cref="SignOutAsync"/>) and releases the client; a client an application's container made is left to the container.</summary>
    /// <returns>The completion.</returns>
    public async ValueTask DisposeAsync()
    {
        try
        {
            await DisposeAsyncCore().ConfigureAwait(false);
        }
        finally
        {
            // Whatever signing out did, the client's HTTP resources are released.
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }
    }

    /// <summary>
    /// Releases the client without signing out; prefer <see cref="DisposeAsync"/>, which ends the server session. A client
    /// an application's container made is left running: the container ends it.
    /// </summary>
    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Ends a client the container made, for the container (see <see cref="NetBrainClientOwner"/>).</summary>
    internal ValueTask ReleaseAsync()
    {
        _releasing = true;
        return DisposeAsync();
    }

    /// <summary>Releases a client the container made, for the container.</summary>
    internal void Release()
    {
        _releasing = true;
        Dispose();
    }

    /// <summary>Signs out, for <see cref="DisposeAsync"/>.</summary>
    /// <returns>The completion.</returns>
    protected virtual ValueTask DisposeAsyncCore() =>
        !_disposed && !Kept && _transport is not null ? new ValueTask(_transport.SignOutAsync(CancellationToken.None)) : ValueTask.CompletedTask;

    /// <summary>Releases the client's HTTP resources.</summary>
    /// <param name="disposing"><see langword="true"/> from <see cref="Dispose()"/>.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (_disposed || Kept) return;
        _disposed = true;
        if (disposing) _provider?.Dispose();
    }

    private async Task<NetBrainService> ResolveAsync()
    {
        if (_pinned is { } pinned) return NetBrainService.Create(Transport, pinned);
        NetBrainProductVersion version;
        try
        {
            version = await NetBrainService.ProductVersionAsync(Transport, CancellationToken.None).ConfigureAwait(false);
        }
        catch (NetBrainApiException refusal) when (refusal.HttpStatus == 404)
        {
            // NetBrain documents Get Product Version from 8.02 on, in every family since: a server that signs in but
            // does not serve it is 7.1 to 8.01, of the 8.x family.
            NetBrainLog.ServiceVersionAssumed(Transport.Logger, Transport.Server, NetBrainServiceVersion.V8);
            return NetBrainService.Create(Transport, NetBrainServiceVersion.V8);
        }
        NetBrainServiceVersion family = version.ServiceVersion ?? throw new InvalidDataException(
            "NetBrain reported the product version '" + version.ProductVersion + "', which names no release this SDK knows; pin the family with WithServiceVersion.");
        NetBrainLog.ServiceVersion(Transport.Logger, Transport.Server, version.ProductVersion, family);
        return NetBrainService.Create(Transport, family);
    }
}
