// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Services;
using Community.NetBrain.Sites;

namespace Community.NetBrain.Samples;

/// <summary>Lesson 3: making changes and reading NetBrain's refusals.</summary>
internal static class ErrorsAndChanges
{
    internal static async Task RefusalsAsync(NetBrainService netbrain, CancellationToken cancellationToken)
    {
        #region refusals
        try
        {
            // Site changes happen inside a transaction, which ends when disposed: committed, or rolled back.
            await using NetBrainSiteTransaction transaction = await netbrain.Sites.BeginTransactionAsync(cancellationToken: cancellationToken);
            await netbrain.Sites.CreateLeafAsync("My Network/US/Branch 12", cancellationToken);
            await transaction.CommitAsync(rebuildSite: true, cancellationToken);
        }
        catch (NetBrainApiException refusal) when (refusal.Kind == NetBrainApiErrorKind.Permission)
        {
            // NetBrain's status code and its kind, whether it answered HTTP 200 or an HTTP error.
            Console.WriteLine($"Not allowed: {refusal.StatusCode} {refusal.StatusDescription} ({refusal.Method} {refusal.Path})");
        }
        catch (NetBrainApiException refusal) when (refusal.Kind == NetBrainApiErrorKind.AlreadyExists)
        {
            Console.WriteLine("The site is there already.");
        }
        #endregion
    }

    internal static async Task NotFoundAsync(NetBrainService netbrain)
    {
        #region notfound
        try
        {
            await netbrain.Users.DeleteAsync("someone-who-left");
        }
        catch (NetBrainApiException gone) when (gone.Kind == NetBrainApiErrorKind.NotFound)
        {
            // A name that matches nothing is the same exception as any other refusal, with Kind NotFound.
        }
        #endregion
    }

    internal static async Task VersionAsync(NetBrainClient client)
    {
        #region version
        try
        {
            NetBrainR13Service r13 = await client.GetServiceAsync<NetBrainR13Service>();
            Console.WriteLine(r13.Plugins);
        }
        catch (NetBrainApiException older) when (older.Kind == NetBrainApiErrorKind.NotSupported)
        {
            // The server's release lacks the family asked for; nothing was sent but Get Product Version.
            Console.WriteLine(older.Message);
        }
        #endregion
    }
}
