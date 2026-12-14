// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Services;

namespace Community.NetBrain.PowerShell;

/// <summary>The base of commands that need the R12 or later service, and report NetBrain's <c>success: false</c> as an error.</summary>
public abstract class NetBrainR12Cmdlet : NetBrainServerCmdlet
{
    private protected NetBrainR12Cmdlet()
    {
    }

    /// <summary>Answers the R12 service, or writes that the server's release is older.</summary>
    private protected NetBrainR12Service? R12(string what) => Require<NetBrainR12Service>(what);

    /// <summary>Writes an error, on the pipeline thread, when NetBrain answered a change with <c>success: false</c>.</summary>
    private protected static void Check(bool succeeded, string what, object? target)
    {
        if (!succeeded)
        {
            NetBrainPipeline.Current?.Post(cmdlet => cmdlet.WriteError(new ErrorRecord(new InvalidOperationException("NetBrain answered success: false to " + what + "."),
                "NetBrainUnsuccessful", ErrorCategory.InvalidResult, target)));
        }
    }
}
