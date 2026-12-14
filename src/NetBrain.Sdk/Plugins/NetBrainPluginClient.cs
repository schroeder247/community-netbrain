// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Plugins;

/// <summary>
/// One private plugin, named by its full path: what <see cref="NetBrainPluginsClient"/>'s indexer answers, without a call
/// (ADR 0009 §6). Each method is the plugins client's method for this path.
/// </summary>
/// <example>
/// <code>
/// NetBrainPluginClient check = netbrain.Plugins[saved.Path!];
/// (string executionId, NetBrainPluginRunStatus status) = await check.RunAndWaitAsync("core1");
/// </code>
/// </example>
public class NetBrainPluginClient
{
    private readonly NetBrainPluginsClient? _plugins;

    /// <summary>Initializes a handle for a mock, which overrides the members it uses.</summary>
    protected NetBrainPluginClient()
    {
        Path = string.Empty;
    }

    internal NetBrainPluginClient(NetBrainPluginsClient plugins, string path)
    {
        _plugins = plugins;
        Path = path;
    }

    /// <summary>Gets the plugin's full path, <c>?domainId=</c> suffix included.</summary>
    public virtual string Path { get; }

    private NetBrainPluginsClient Plugins =>
        _plugins ?? throw new InvalidOperationException("This handle was made for a mock; override the members the test uses.");

    /// <summary>Answers the plugin.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The plugin.</returns>
    /// <exception cref="NetBrainApiException">NetBrain has no plugin at this path (791006, <see cref="NetBrainApiErrorKind.NotFound"/>), or refused.</exception>
    public virtual Task<NetBrainPlugin> GetAsync(CancellationToken cancellationToken = default) => Plugins.GetPluginByPathAsync(Path, cancellationToken);

    /// <summary>Answers the plugin, or <see langword="null"/> when NetBrain says it has none at this path.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The plugin, or <see langword="null"/>.</returns>
    public virtual Task<NetBrainPlugin?> FindAsync(CancellationToken cancellationToken = default) => Plugins.FindPluginByPathAsync(Path, cancellationToken);

    /// <summary>Runs the plugin once, as Debug Run does; the call only submits the run.</summary>
    /// <param name="input">The text its <c>run(input)</c> gets, if any.</param>
    /// <param name="executionId">An id to give the run; NetBrain makes one when <see langword="null"/>.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The run's id.</returns>
    public virtual Task<string> StartAsync(string? input = null, string? executionId = null, CancellationToken cancellationToken = default) =>
        Plugins.StartAsync(Path, input, executionId, cancellationToken);

    /// <summary>Runs the plugin once and waits for the run to finish.</summary>
    /// <param name="input">The text its <c>run(input)</c> gets, if any.</param>
    /// <param name="pollInterval">How often to ask; 3 seconds when <see langword="null"/>.</param>
    /// <param name="timeout">How long to wait in all; 10 minutes when <see langword="null"/>.</param>
    /// <param name="cancellationToken">Cancels the wait (the run goes on on the server).</param>
    /// <returns>The run's id and how it finished.</returns>
    /// <exception cref="TimeoutException">The run had not finished after <paramref name="timeout"/>.</exception>
    public virtual Task<(string ExecutionId, NetBrainPluginRunStatus Status)> RunAndWaitAsync(string? input = null, TimeSpan? pollInterval = null, TimeSpan? timeout = null,
        CancellationToken cancellationToken = default) =>
        Plugins.RunAndWaitAsync(Path, input, pollInterval, timeout, cancellationToken);

    /// <summary>Answers the path.</summary>
    /// <returns>The path.</returns>
    public override string ToString() => Path;
}
