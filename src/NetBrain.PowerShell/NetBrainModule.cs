// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Diagnostics.CodeAnalysis;
using System.Management.Automation;
using System.Management.Automation.Runspaces;

namespace Community.NetBrain.PowerShell;

/// <summary>
/// The module's lifetime: when PowerShell exits normally (<c>exit</c>, closing the host) every live connection signs out,
/// and when the module is removed from a runspace that runspace's connections do, so no NetBrain session waits for the
/// server's idle timeout. A process that is killed
/// cannot sign out; <c>Connect-NBServer -SessionPerCommand</c>, or OAuth client credentials on R12 and later, leave no
/// session to begin with.
/// </summary>
public sealed class NetBrainModule : IModuleAssemblyInitializer, IModuleAssemblyCleanup
{
    private static int s_hooked;

    /// <inheritdoc/>
    public void OnImport()
    {
        // Once per process: other runspaces may still hold connections after this one removes the module.
        if (Interlocked.Exchange(ref s_hooked, 1) == 0) AppDomain.CurrentDomain.ProcessExit += OnProcessExit;
    }

    /// <inheritdoc/>
    public void OnRemove(PSModuleInfo psModuleInfo) => SignOut(NetBrainContext.Of(Runspace.DefaultRunspace).RemoveAll());

    private static void OnProcessExit(object? sender, EventArgs e) => SignOut([.. NetBrainContext.Live]);

    [SuppressMessage("ApiDesign", "RS0030:Do not use banned APIs", Justification = "Process exit and module removal are synchronous; the sign-outs run together and the wait ends after five seconds on its own token.")]
    private static void SignOut(IReadOnlyList<NetBrainConnection> live)
    {
        if (live.Count == 0) return;
        using CancellationTokenSource limit = new(TimeSpan.FromSeconds(5), TimeProvider.System);
        try
        {
            Task.WhenAll(live.Select(c => c.Client.DisposeAsync().AsTask())).WaitAsync(limit.Token).GetAwaiter().GetResult();
        }
        catch (OperationCanceledException)
        {
            // What did not answer in time ends at the server's idle timeout.
        }
    }
}
