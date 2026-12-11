// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Services;

namespace Community.NetBrain.PowerShell;

/// <summary>
/// Represents a connection <c>Connect-NBServer</c> made: one NetBrain server, its client and the service of its release
/// family. Commands take it with <c>-Connection</c> (alias <c>-Session</c>) or use the current one.
/// </summary>
public sealed class NetBrainConnection
{
    internal NetBrainConnection(string name, NetBrainClient client, NetBrainService service, string signedInAs, bool sessionPerCommand)
    {
        Name = name;
        Client = client;
        Service = service;
        SignedInAs = signedInAs;
        SessionPerCommand = sessionPerCommand;
    }

    /// <summary>Gets the connection's name.</summary>
    public string Name { get; }

    /// <summary>Gets the server.</summary>
    public Uri Server => Client.Endpoint;

    /// <summary>Gets the release family the server is on.</summary>
    public NetBrainServiceVersion ServiceVersion => Service.Version;

    /// <summary>Gets who the connection signs in as.</summary>
    public string SignedInAs { get; }

    /// <summary>
    /// Gets whether each command signs in at its start and out at its end, so no NetBrain session outlives a command
    /// (<c>Connect-NBServer -SessionPerCommand</c>).
    /// </summary>
    public bool SessionPerCommand { get; }

    /// <summary>Gets the SDK client.</summary>
    public NetBrainClient Client { get; }

    /// <summary>Gets the service of the server's release family.</summary>
    public NetBrainService Service { get; }

    /// <inheritdoc/>
    public override string ToString() => Name + " (" + Server.GetLeftPart(UriPartial.Authority) + ", " + ServiceVersion + ")";
}
