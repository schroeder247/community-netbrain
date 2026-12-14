// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Diagnostics.CodeAnalysis;
using System.Management.Automation;
using Community.NetBrain.Sites;

namespace Community.NetBrain.PowerShell;

/// <summary>
/// The base of the commands that change sites. NetBrain makes site changes only inside a site transaction, which locks
/// site changes for the whole system while it is open; so each command collects what its input asks for, then makes all
/// of it in one transaction of its own, and always ends that transaction: committed when every change succeeded,
/// discarded when one failed or the command was stopped (Ctrl+C).
/// </summary>
public abstract class NetBrainSiteCmdlet : NetBrainServerCmdlet
{
    private NetBrainSiteTransaction? _transaction;

    private protected NetBrainSiteCmdlet()
    {
    }

    /// <summary>
    /// <para type="description">Has NetBrain rebuild the sites when the changes are committed; a dynamic search fills its site only then.</para>
    /// </summary>
    [Parameter]
    public SwitchParameter Rebuild { get; set; }

    /// <summary>
    /// Makes <paramref name="changes"/> in one new site transaction and commits it; on failure writes the error, and the
    /// transaction is discarded.
    /// </summary>
    private protected bool TryChange(NetBrainSitesClient sites, Func<CancellationToken, Task> changes, object? target) =>
        TryRun(async ct =>
        {
            NetBrainSiteTransaction transaction = await sites.BeginTransactionAsync(ct).ConfigureAwait(false);
            Volatile.Write(ref _transaction, transaction);
            await using (transaction.ConfigureAwait(false))
            {
                await changes(ct).ConfigureAwait(false);
                await transaction.CommitAsync(Rebuild.IsPresent, ct).ConfigureAwait(false);
            }
        }, target);

    /// <summary>Ends a transaction a stopped command left behind, before a per-command session signs out.</summary>
    /// <param name="disposing"><see langword="true"/> from <see cref="NetBrainServerCmdlet.Dispose()"/>.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && Interlocked.Exchange(ref _transaction, null) is { } transaction) End(transaction);
        base.Dispose(disposing);
    }

    // A stopped command's work ends its transaction on its own, but after the command has returned; this waits for that
    // end (or makes it), so no transaction outlives the command and a per-command session is not signed out under it.
    [SuppressMessage("ApiDesign", "RS0030:Do not use banned APIs", Justification = "Dispose is synchronous and runs after a stopped pipeline; ending the transaction waits at most five seconds.")]
    private static void End(NetBrainSiteTransaction transaction)
    {
        try
        {
            transaction.DisposeAsync().AsTask().WaitAsync(TimeSpan.FromSeconds(5), TimeProvider.System).GetAwaiter().GetResult();
        }
        catch (TimeoutException)
        {
            // NetBrain drops the transaction 30 seconds after its last heartbeat, discarding what it did not commit.
        }
    }
}
