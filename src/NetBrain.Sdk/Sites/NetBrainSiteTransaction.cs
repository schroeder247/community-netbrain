// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Http;
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.Sites;

/// <summary>
/// An open NetBrain site transaction (<see cref="NetBrainSitesClient.BeginTransactionAsync(CancellationToken)"/>): every site change is made
/// inside one, and nothing it changes takes effect until <see cref="CommitAsync"/>. Dispose it with <c>await using</c>:
/// disposing ends it whatever happened, so an exception, a cancellation or a forgotten commit discards the changes and
/// releases NetBrain's site lock instead of leaving it held.
/// </summary>
/// <remarks>
/// <para>
/// NetBrain's model (its Site Management pages, in every release from 7.1 to R13): a transaction is opened with
/// <c>POST /V1/CMDB/Sites/Transactions</c> and belongs to the session, so it has no id; while it is open it locks site
/// changes for the whole system. <c>PUT</c> commits the changes made since it was opened (and rebuilds the sites when
/// asked to); <c>DELETE</c> discards whatever is not committed and gives the lock back. NetBrain drops a transaction
/// that sees no site call and no heartbeat (<c>POST …/Transactions/Heartbeat</c>) for 30 seconds, and lets another user
/// take the lock, so the changes made so far are lost.
/// </para>
/// <para>
/// This type follows that model so a transaction cannot be left open by mistake: while it is open it sends a heartbeat
/// every interval on the client's <see cref="TimeProvider"/>; <see cref="CommitAsync"/> commits and then ends it, as
/// NetBrain's own call sequence does (commit, then remove to release the lock); <see cref="DisposeAsync"/> ends it if
/// nothing else did, and never throws for NetBrain's or the network's failure, so it cannot hide the exception that
/// brought the caller there. A transaction dropped without being disposed stops its heartbeats once it is collected,
/// and NetBrain discards it 30 seconds later.
/// </para>
/// <para>
/// Since NetBrain keeps one transaction per session and a <see cref="NetBrainClient"/> has one session, a client has
/// at most one open site transaction: open the next once this one has ended.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// await using NetBrainSiteTransaction transaction = await netbrain.Sites.BeginTransactionAsync();
/// await netbrain.Sites.CreateLeafAsync("My Network/EMEA/Berlin");
/// await netbrain.Sites.AddDevicesAsync(NetBrainSiteSelector.ByPath("My Network/EMEA/Berlin"), ["ber-core1", "ber-core2"]);
/// await transaction.CommitAsync(rebuildSite: true);
/// </code>
/// </example>
public class NetBrainSiteTransaction : IAsyncDisposable
{
    internal const string TransactionsPath = "/V1/CMDB/Sites/Transactions";
    private const string HeartbeatPath = TransactionsPath + "/Heartbeat";

    // Waiting longer than this to end a transaction is pointless: NetBrain drops it on its own by then.
    private static readonly TimeSpan s_endLimit = TimeSpan.FromSeconds(30);

    private readonly NetBrainTransport? _transport;
    private readonly CancellationTokenSource _stop = new();
    private readonly Lock _gate = new();
    private Task _heartbeats = Task.CompletedTask;
    private Task? _end;
    private volatile bool _committed;

    /// <summary>Initializes a transaction for a mock, which overrides the members it uses.</summary>
    protected NetBrainSiteTransaction()
    {
    }

    internal NetBrainSiteTransaction(NetBrainTransport transport) => _transport = transport;

    /// <summary>Gets whether the transaction is open: neither committed nor ended.</summary>
    public virtual bool IsOpen => !_committed && Volatile.Read(ref _end) is null;

    /// <summary>Gets whether <see cref="CommitAsync"/> committed the transaction's changes.</summary>
    public virtual bool IsCommitted => _committed;

    /// <summary>Gets the end of the transaction once it is ending, for the next one to wait for (its DELETE must reach NetBrain first).</summary>
    internal Task Ended => Volatile.Read(ref _end) ?? Task.CompletedTask;

    private NetBrainTransport Transport =>
        _transport ?? throw new InvalidOperationException("This transaction was made for a mock; override the members the test uses.");

    /// <summary>
    /// Tells NetBrain the transaction is still in use (<c>POST /V1/CMDB/Sites/Transactions/Heartbeat</c>). The
    /// transaction sends one every heartbeat interval by itself; call this only when the interval is off
    /// (<see cref="Timeout.InfiniteTimeSpan"/>).
    /// </summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    /// <exception cref="InvalidOperationException">The transaction is committed or ended.</exception>
    public virtual Task HeartbeatAsync(CancellationToken cancellationToken = default)
    {
        ThrowIfNotOpen();
        return Transport.SendAsync(NetBrainRequest.Post(HeartbeatPath), cancellationToken);
    }

    /// <summary>
    /// Commits the changes made since the transaction began (<c>PUT /V1/CMDB/Sites/Transactions</c>), then ends it,
    /// releasing NetBrain's site lock. When NetBrain refuses the commit, the transaction stays open and disposing it
    /// discards the changes.
    /// </summary>
    /// <param name="rebuildSite">Whether NetBrain rebuilds the sites, which a dynamic search needs to fill a site.</param>
    /// <param name="cancellationToken">Cancels the commit.</param>
    /// <returns>The completion of the commit; a failure to release the lock afterwards is logged, not thrown, since the commit took effect.</returns>
    /// <exception cref="InvalidOperationException">The transaction is already committed or ended.</exception>
    /// <remarks>
    /// The page's prose says a commit always rebuilds the sites, its table makes <c>rebuildSite</c> optional and false by
    /// default, and R11.1b and later pass <c>true</c> to have a dynamic search fill its site; this follows the table and
    /// always sends the flag.
    /// </remarks>
    public virtual async Task CommitAsync(bool rebuildSite = false, CancellationToken cancellationToken = default)
    {
        ThrowIfNotOpen();
        NetBrainRequest request = NetBrainRequest.Put(TransactionsPath)
            .Body(new CommitSiteTransactionRequest(rebuildSite), SitesJsonContext.Default.CommitSiteTransactionRequest);
        await Transport.SendAsync(request, cancellationToken).ConfigureAwait(false);
        _committed = true;
        NetBrainLog.SiteTransactionCommitted(Transport.Logger, Transport.Server, rebuildSite);
        await EndQuietlyAsync().ConfigureAwait(false);
    }

    /// <summary>
    /// Discards the changes made since the transaction began and ends it (<c>DELETE /V1/CMDB/Sites/Transactions</c>),
    /// releasing NetBrain's site lock. Disposing does the same without being asked; call this to see a failure.
    /// </summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    /// <exception cref="InvalidOperationException">The transaction is already committed or ended.</exception>
    public virtual Task RollbackAsync(CancellationToken cancellationToken = default)
    {
        ThrowIfNotOpen();
        return EndAsync(cancellationToken);
    }

    /// <summary>
    /// Ends the transaction unless it has ended: discards what is not committed and releases NetBrain's site lock. A
    /// failure is logged, never thrown; NetBrain then drops the transaction 30 seconds after its last heartbeat.
    /// </summary>
    /// <returns>The completion.</returns>
    public async ValueTask DisposeAsync()
    {
        await DisposeAsyncCore().ConfigureAwait(false);
        GC.SuppressFinalize(this);
    }

    /// <summary>Ends the transaction, for <see cref="DisposeAsync"/>.</summary>
    /// <returns>The completion; it does not fail.</returns>
    protected virtual ValueTask DisposeAsyncCore() => _transport is null ? ValueTask.CompletedTask : new ValueTask(EndQuietlyAsync());

    /// <summary>Starts the heartbeats, once NetBrain has opened the transaction.</summary>
    internal void Start(TimeSpan heartbeatInterval)
    {
        if (heartbeatInterval != Timeout.InfiniteTimeSpan)
            _heartbeats = HeartbeatsAsync(new WeakReference<NetBrainSiteTransaction>(this), Transport, heartbeatInterval, _stop.Token);
        NetBrainLog.SiteTransactionBegun(Transport.Logger, Transport.Server, heartbeatInterval);
    }

    /// <summary>Marks a transaction NetBrain did not open as ended, with nothing to end on the server.</summary>
    internal void Abandon()
    {
        lock (_gate)
        {
            _end ??= Task.CompletedTask;
        }
        _stop.Dispose();
    }

    private void ThrowIfNotOpen()
    {
        if (_committed) throw new InvalidOperationException("The site transaction is committed; begin a new one for further changes.");
        if (Volatile.Read(ref _end) is not null) throw new InvalidOperationException("The site transaction has ended; begin a new one for further changes.");
    }

    // A failure to end is logged where it happens; disposing and committing do not throw it.
    private async Task EndQuietlyAsync() => await EndAsync(CancellationToken.None).ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);

    // Every way of ending (commit, rollback, dispose, from any thread) shares one DELETE.
    private Task EndAsync(CancellationToken cancellationToken)
    {
        lock (_gate)
        {
            return _end ??= EndOnceAsync(cancellationToken);
        }
    }

    private async Task EndOnceAsync(CancellationToken cancellationToken)
    {
        await _stop.CancelAsync().ConfigureAwait(false);
        await _heartbeats.ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
        using CancellationTokenSource limit = new(s_endLimit, Transport.Time);
        using CancellationTokenSource linked = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, limit.Token);
        try
        {
            await Transport.SendAsync(NetBrainRequest.Delete(TransactionsPath), linked.Token).ConfigureAwait(false);
        }
        catch (Exception failure) when (failure is NetBrainApiException or HttpRequestException or TimeoutException or OperationCanceledException)
        {
            NetBrainLog.SiteTransactionEndFailed(Transport.Logger, Transport.Server, failure.Message);
            throw;
        }
        finally
        {
            _stop.Dispose();
        }
        if (_committed) NetBrainLog.SiteTransactionReleased(Transport.Logger, Transport.Server);
        else NetBrainLog.SiteTransactionDiscarded(Transport.Logger, Transport.Server);
    }

    // Static, and holding its transaction weakly, so that a transaction its caller dropped is collected and stops here.
    private static async Task HeartbeatsAsync(WeakReference<NetBrainSiteTransaction> owner, NetBrainTransport transport, TimeSpan interval, CancellationToken stop)
    {
        // A periodic timer on the client's clock: heartbeats go out an interval apart however long a reply takes.
        using PeriodicTimer timer = new(interval, transport.Time);
        while (true)
        {
            try
            {
                if (!await timer.WaitForNextTickAsync(stop).ConfigureAwait(false)) return;
            }
            catch (OperationCanceledException) when (stop.IsCancellationRequested)
            {
                return;
            }
            if (!owner.TryGetTarget(out _)) return;
            try
            {
                await transport.SendAsync(NetBrainRequest.Post(HeartbeatPath), stop).ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (stop.IsCancellationRequested)
            {
                return;
            }
            catch (Exception failure) when (failure is NetBrainApiException or HttpRequestException or TimeoutException or OperationCanceledException)
            {
                // The next call that needs the transaction fails if NetBrain dropped it; until then, keep it alive.
                NetBrainLog.SiteHeartbeatFailed(transport.Logger, transport.Server, failure.Message);
            }
        }
    }
}
