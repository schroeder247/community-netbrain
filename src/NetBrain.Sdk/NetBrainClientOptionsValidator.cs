// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Microsoft.Extensions.Options;

namespace Community.NetBrain;

/// <summary>
/// The rules a client's options keep (ADR 0009 §5). <see cref="NetBrainClientBuilder.Build"/> runs them, and
/// <see cref="NetBrainServiceCollectionExtensions.AddNetBrainClient(Microsoft.Extensions.DependencyInjection.IServiceCollection, string?)"/>
/// registers them with <c>ValidateOnStart</c>, so a host stops at start with every broken rule listed.
/// </summary>
public sealed class NetBrainClientOptionsValidator : IValidateOptions<NetBrainClientOptions>
{
    /// <summary>The most retries a client takes.</summary>
    public const int MostRetries = 10;

    /// <inheritdoc/>
    public ValidateOptionsResult Validate(string? name, NetBrainClientOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        List<string> failures = [];
        if (options.Endpoint is not { } endpoint)
            failures.Add("Name the NetBrain server with WithEndpoint, or Endpoint in configuration.");
        else if (!endpoint.IsAbsoluteUri)
            failures.Add("The server's address must be absolute, such as https://netbrain.example.com.");
        else if (options.Credential is not null && endpoint.Scheme != Uri.UriSchemeHttps && !endpoint.IsLoopback && !options.AllowUnencryptedCredentials)
            failures.Add("The credential would travel unencrypted to " + endpoint.Host + "; use https, or call AllowUnencryptedCredentials to accept that.");
        if (options.Credential is null)
            failures.Add("Say how to sign in with WithLogin, WithTokenUser or WithClientSecret, or UserName, TokenUser or ClientId in configuration.");
        if (options.ServiceVersion is { } family && !Enum.IsDefined(family))
            failures.Add("ServiceVersion " + family + " is not a NetBrain release family.");
        if (options.Timeout <= TimeSpan.Zero)
            failures.Add("Timeout must be longer than zero.");
        if (options.MaxRetries is < 0 or > MostRetries)
            failures.Add("MaxRetries must be from 0 to " + MostRetries + ".");
        if (options.DomainName is not null && options.TenantName is null && options.TenantId is null)
            failures.Add("A domain is looked up in a tenant: name the tenant too.");
        return failures.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(failures);
    }
}
