// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Diagnostics.CodeAnalysis;
using System.Management.Automation;

namespace Community.NetBrain.PowerShell;

/// <summary>
/// The module's lifetime: when PowerShell exits normally (<c>exit</c>, closing the host) or the module is removed, every
/// live connection signs out, so no NetBrain session waits for the server's idle timeout. A process that is killed
/// cannot sign out; <c>Connect-NBServer -SessionPerCommand</c>, or OAuth client credentials on R12 and later, leave no
/// session to begin with.
/// </summary>
public sealed class NetBrainModule : IModuleAssemblyInitializer, IModuleAssemblyCleanup
{
    /// <inheritdoc/>
    public void OnImport() => AppDomain.CurrentDomain.ProcessExit += OnProcessExit;

    /// <inheritdoc/>
    public void OnRemove(PSModuleInfo psModuleInfo)
    {
        AppDomain.CurrentDomain.ProcessExit -= OnProcessExit;
        SignOutAll();
    }

    private static void OnProcessExit(object? sender, EventArgs e) => SignOutAll();

    [SuppressMessage("ApiDesign", "RS0030:Do not use banned APIs", Justification = "Process exit and module removal are synchronous; the sign-outs run together and the wait ends after five seconds on its own token.")]
    private static void SignOutAll()
    {
        NetBrainConnection[] live = [.. NetBrainContext.Live];
        if (live.Length == 0) return;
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
