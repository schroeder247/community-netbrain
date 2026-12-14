// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Community.NetBrain;

/// <summary>
/// Builds one <see cref="NetBrainClient"/> over a container of its own, which the client owns and disposes (ADR 0009 §5).
/// The verbs are in <see cref="NetBrainClientBuilderExtensions"/>; <see cref="Build"/> ends the chain.
/// </summary>
/// <example>
/// <code>
/// await using NetBrainClient client = NetBrainClient.CreateBuilder()
///     .WithEndpoint("netbrain.example.com")
///     .WithLogin(userName, password)
///     .Build();
/// </code>
/// </example>
public sealed class NetBrainClientBuilder : INetBrainClientBuilder
{
    private bool _built;

    internal NetBrainClientBuilder()
    {
        Services = new ServiceCollection();
        NetBrainClientRegistration.AddClient(Services, Name, standalone: true);
    }

    /// <inheritdoc/>
    public string Name => Options.DefaultName;

    /// <inheritdoc/>
    public IServiceCollection Services { get; }

    /// <summary>Builds the client. Nothing is sent until the first call. A builder builds once.</summary>
    /// <returns>The client, which owns this builder's container.</returns>
    /// <exception cref="InvalidOperationException">
    /// The options break a rule of <see cref="NetBrainClientOptionsValidator"/> (no server, no credential, a credential that
    /// would travel unencrypted, ...), or the builder has built already.
    /// </exception>
    public NetBrainClient Build()
    {
        if (_built) throw new InvalidOperationException("This builder has built its client; start another with NetBrainClient.CreateBuilder().");
        _built = true;
        ServiceProvider provider = Services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
        try
        {
            return NetBrainClientRegistration.Create(provider, Name, provider);
        }
        catch (OptionsValidationException invalid)
        {
            provider.Dispose();
            throw new InvalidOperationException(string.Join(" ", invalid.Failures), invalid);
        }
        catch
        {
            provider.Dispose();
            throw;
        }
    }
}
