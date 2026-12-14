// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Services;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Community.NetBrain;

/// <summary>
/// Reports whether a <see cref="NetBrainClient"/> can sign in and be answered (ADR 0009 §9): it reads the product version,
/// signing in first if it must. Healthy reports the release family and version; a failure reports the registration's
/// failure status with the error's kind. Register it with
/// <see cref="NetBrainHealthChecksBuilderExtensions.AddNetBrain"/>.
/// </summary>
public sealed class NetBrainHealthCheck : IHealthCheck
{
    private readonly NetBrainClient _client;

    /// <summary>Initializes a check of <paramref name="client"/>.</summary>
    /// <param name="client">The client.</param>
    public NetBrainHealthCheck(NetBrainClient client)
    {
        ArgumentNullException.ThrowIfNull(client);
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(context);
        try
        {
            NetBrainProductVersion version = await _client.GetProductVersionAsync(cancellationToken).ConfigureAwait(false);
            NetBrainService service = await _client.GetServiceAsync(cancellationToken).ConfigureAwait(false);
            return HealthCheckResult.Healthy("NetBrain " + version.ProductVersion + " answered.", new Dictionary<string, object>
            {
                ["netbrain.version"] = version.ProductVersion,
                ["netbrain.release_family"] = service.Version.ToString(),
            });
        }
        catch (Exception failure) when (failure is NetBrainApiException or HttpRequestException or TimeoutException or InvalidDataException or NotSupportedException)
        {
            string kind = failure is NetBrainApiException refused ? refused.Kind.ToString() : failure.GetType().Name;
            return new HealthCheckResult(context.Registration.FailureStatus, "NetBrain did not answer: " + kind + ".", failure,
                new Dictionary<string, object> { ["error.type"] = kind });
        }
    }
}
