// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Collections;
using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using System.Management.Automation;
using System.Management.Automation.Language;
using System.Management.Automation.Runspaces;
using System.Runtime.CompilerServices;
using Community.NetBrain.Services;

namespace Community.NetBrain.PowerShell;

/// <summary>
/// Completes a parameter with names the connected server lists: tenants, domains, device groups, discovery tasks and
/// roles. The connection is the command's <c>-Connection</c> or the current one; a connection that signs in for each
/// command is never asked, and nothing is offered when the server does not answer within a few seconds. Names are kept
/// for a minute per connection, so pressing Tab again does not ask again.
/// </summary>
public abstract class NetBrainNameCompleter : IArgumentCompleter
{
    private static readonly System.Buffers.SearchValues<char> s_needsQuotes = System.Buffers.SearchValues.Create(" '\"$`;,(){}[]@#|&<>");
    private static readonly TimeSpan s_answerWithin = TimeSpan.FromSeconds(5);
    private static readonly TimeSpan s_keepFor = TimeSpan.FromMinutes(1);
    private static readonly ConditionalWeakTable<NetBrainConnection, ConcurrentDictionary<string, (long At, string[] Names)>> s_cache = [];

    private protected NetBrainNameCompleter()
    {
    }

    /// <inheritdoc/>
    public IEnumerable<CompletionResult> CompleteArgument(string commandName, string parameterName, string wordToComplete, CommandAst commandAst, IDictionary fakeBoundParameters)
    {
        ArgumentNullException.ThrowIfNull(fakeBoundParameters);
        string typed = (wordToComplete ?? string.Empty).Trim('\'', '"');
        if (ConnectionOf(fakeBoundParameters) is not { SessionPerCommand: false } connection) return [];
        string key = GetType().Name + "|" + Bound(fakeBoundParameters, "Tenant");
        string[] names = NamesOf(connection, key, fakeBoundParameters);
        return names
            .Where(n => n.StartsWith(typed, StringComparison.OrdinalIgnoreCase))
            .Order(StringComparer.OrdinalIgnoreCase)
            .Select(n => new CompletionResult(Quoted(n), n, CompletionResultType.ParameterValue, n));
    }

    /// <summary>Answers the names to offer.</summary>
    /// <param name="service">The connected server.</param>
    /// <param name="bound">The parameters already typed, as PowerShell has parsed them.</param>
    /// <param name="cancellationToken">Ends the wait after a few seconds.</param>
    /// <returns>The names.</returns>
    private protected abstract Task<IEnumerable<string>> ListAsync(NetBrainService service, IDictionary bound, CancellationToken cancellationToken);

    /// <summary>Answers a parameter already typed on the command line, as text.</summary>
    private protected static string? Bound(IDictionary bound, string name) => bound.Contains(name) ? bound[name]?.ToString() : null;

    [SuppressMessage("ApiDesign", "RS0030:Do not use banned APIs", Justification = "IArgumentCompleter is synchronous: this wait is bounded by s_answerWithin and runs only when the user presses Tab.")]
    private string[] NamesOf(NetBrainConnection connection, string key, IDictionary bound)
    {
        ConcurrentDictionary<string, (long At, string[] Names)> cache = s_cache.GetOrCreateValue(connection);
        TimeProvider time = TimeProvider.System;
        if (cache.TryGetValue(key, out (long At, string[] Names) kept) && time.GetElapsedTime(kept.At) < s_keepFor) return kept.Names;
        try
        {
            using CancellationTokenSource cancel = new(s_answerWithin, time);
            string[] names = [.. ListAsync(connection.Service, bound, cancel.Token).WaitAsync(s_answerWithin, time, cancel.Token).GetAwaiter().GetResult()];
            cache[key] = (time.GetTimestamp(), names);
            return names;
        }
        catch (Exception failure) when (failure is NetBrainApiException or NetBrainVersionException or NetBrainNotFoundException
            or OperationCanceledException or TimeoutException or HttpRequestException)
        {
            // Tab completion offers nothing rather than an error in the middle of typing.
            return [];
        }
    }

    private static NetBrainConnection? ConnectionOf(IDictionary bound)
    {
        NetBrainContext context = NetBrainContext.Of(Runspace.DefaultRunspace);
        return bound.Contains("Connection")
            ? bound["Connection"] switch
            {
                NetBrainConnection connection => connection,
                PSObject { BaseObject: NetBrainConnection connection } => connection,
                string name => context.Find(name),
                _ => null,
            }
            : context.Current;
    }

    private static string Quoted(string name) =>
        name.AsSpan().ContainsAny(s_needsQuotes) ? "'" + name.Replace("'", "''", StringComparison.Ordinal) + "'" : name;
}

/// <summary>Completes tenant names.</summary>
public sealed class NetBrainTenantCompleter : NetBrainNameCompleter
{
    private protected override async Task<IEnumerable<string>> ListAsync(NetBrainService service, IDictionary bound, CancellationToken cancellationToken) =>
        (await service.Tenants.ListAsync(cancellationToken).ConfigureAwait(false)).Select(t => t.Name);
}

/// <summary>Completes domain names: of the tenant typed as <c>-Tenant</c>, or of every tenant the user can see.</summary>
public sealed class NetBrainDomainCompleter : NetBrainNameCompleter
{
    private protected override async Task<IEnumerable<string>> ListAsync(NetBrainService service, IDictionary bound, CancellationToken cancellationToken)
    {
        string? tenant = Bound(bound, "Tenant");
        IEnumerable<Tenants.NetBrainTenant> tenants = (await service.Tenants.ListAsync(cancellationToken).ConfigureAwait(false))
            .Where(t => tenant is null || string.Equals(t.Name, tenant, StringComparison.OrdinalIgnoreCase) || string.Equals(t.Id, tenant, StringComparison.OrdinalIgnoreCase));
        List<string> names = [];
        foreach (Tenants.NetBrainTenant each in tenants)
            names.AddRange((await service.Tenants.ListDomainsAsync(each.Id, cancellationToken).ConfigureAwait(false)).Select(d => d.Name));
        return names.Distinct(StringComparer.OrdinalIgnoreCase);
    }
}

/// <summary>Completes device group names.</summary>
public sealed class NetBrainDeviceGroupCompleter : NetBrainNameCompleter
{
    private protected override async Task<IEnumerable<string>> ListAsync(NetBrainService service, IDictionary bound, CancellationToken cancellationToken) =>
        (await service.DeviceGroups.ListAsync(cancellationToken).ConfigureAwait(false)).Select(g => g.Name);
}

/// <summary>Completes discovery task names.</summary>
public sealed class NetBrainDiscoveryTaskCompleter : NetBrainNameCompleter
{
    private protected override async Task<IEnumerable<string>> ListAsync(NetBrainService service, IDictionary bound, CancellationToken cancellationToken) =>
        (await service.Discovery.ListAsync(cancellationToken).ConfigureAwait(false)).Select(t => t.Name);
}

/// <summary>Completes role names.</summary>
public sealed class NetBrainRoleCompleter : NetBrainNameCompleter
{
    private protected override async Task<IEnumerable<string>> ListAsync(NetBrainService service, IDictionary bound, CancellationToken cancellationToken) =>
        (await service.Roles.ListAsync(cancellationToken).ConfigureAwait(false)).Select(r => r.Name);
}
