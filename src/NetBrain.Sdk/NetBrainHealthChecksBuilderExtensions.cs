// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Community.NetBrain;

/// <summary>Adds a <see cref="NetBrainHealthCheck"/> to an application's health checks (ADR 0009 §9).</summary>
public static class NetBrainHealthChecksBuilderExtensions
{
    /// <summary>Adds a check of a client registered with <c>AddNetBrainClient</c>.</summary>
    /// <example><code>builder.Services.AddHealthChecks().AddNetBrain("prod", tags: ["ready"]);</code></example>
    /// <param name="builder">The health checks builder.</param>
    /// <param name="clientName">The client's name, or <see langword="null"/> for the default client.</param>
    /// <param name="name">The check's name; <c>netbrain</c>, or <c>netbrain:</c> and the client's name, by default.</param>
    /// <param name="failureStatus">The status a failure reports; <see cref="HealthStatus.Unhealthy"/> by default.</param>
    /// <param name="tags">Tags to filter checks by.</param>
    /// <param name="timeout">How long the check may take.</param>
    /// <returns>The builder.</returns>
    public static IHealthChecksBuilder AddNetBrain(this IHealthChecksBuilder builder, string? clientName = null, string? name = null,
        HealthStatus? failureStatus = null, IEnumerable<string>? tags = null, TimeSpan? timeout = null)
    {
        ArgumentNullException.ThrowIfNull(builder);
        return builder.Add(new HealthCheckRegistration(
            name ?? (clientName is null ? "netbrain" : "netbrain:" + clientName),
            provider => new NetBrainHealthCheck(clientName is null
                ? provider.GetRequiredService<NetBrainClient>()
                : provider.GetRequiredKeyedService<NetBrainClient>(clientName)),
            failureStatus,
            tags,
            timeout));
    }
}
