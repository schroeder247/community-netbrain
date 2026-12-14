// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Microsoft.Extensions.DependencyInjection;

namespace Community.NetBrain;

/// <summary>
/// Builds a <see cref="NetBrainClient"/>: the same verbs whether it comes from <see cref="NetBrainClient.CreateBuilder"/>
/// or from <see cref="NetBrainServiceCollectionExtensions.AddNetBrainClient(IServiceCollection, string?)"/> (ADR 0009 §5).
/// Like <see cref="IHttpClientBuilder"/>, it has a name and the services the verbs register through; every verb is an
/// extension in <see cref="NetBrainClientBuilderExtensions"/>.
/// </summary>
public interface INetBrainClientBuilder
{
    /// <summary>Gets the client's name: the key it is registered under, and the name of its options.</summary>
    string Name { get; }

    /// <summary>Gets the services the verbs register through.</summary>
    IServiceCollection Services { get; }
}
