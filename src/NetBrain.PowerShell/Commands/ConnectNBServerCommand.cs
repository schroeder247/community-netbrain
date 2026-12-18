// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using System.Net;
using System.Security;
using Community.NetBrain.Services;
using Microsoft.Extensions.Logging;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Connects to a NetBrain server and makes it the current connection.</para>
/// <para type="description">Signs in (a user login, a Token User token or OAuth client credentials), works out the server's release family and keeps the connection for later commands. The connection signs out on Disconnect-NBServer, Remove-Module and when PowerShell exits; with -SessionPerCommand each command signs in and out itself, so no session outlives a command.</para>
/// </summary>
[Cmdlet(VerbsCommunications.Connect, "NBServer", DefaultParameterSetName = Login)]
[Alias("New-NBSession")]
[OutputType(typeof(NetBrainConnection))]
public sealed class ConnectNBServerCommand : NetBrainCmdlet
{
    private const string Login = "Login";
    private const string TokenUserSet = "TokenUser";
    private const string ClientSet = "ClientCredential";
    private static readonly ILoggerFactory s_logging = LoggerFactory.Create(b => b.SetMinimumLevel(LogLevel.Trace).AddProvider(NetBrainLogBridge.Instance));

    /// <summary><para type="description">The server: a host name (https is assumed) or an address such as https://netbrain.example.com:8443.</para></summary>
    [Parameter(Mandatory = true, Position = 0)]
    [Alias("Host", "Uri")]
    public string Server { get; set; } = string.Empty;

    /// <summary><para type="description">The NetBrain user and password.</para></summary>
    [Parameter(Mandatory = true, ParameterSetName = Login)]
    public PSCredential Credential { get; set; } = PSCredential.Empty;

    /// <summary><para type="description">The external authentication server (LDAP, AD or TACACS+) an external user belongs to.</para></summary>
    [Parameter(ParameterSetName = Login)]
    public string? AuthenticationServer { get; set; }

    /// <summary><para type="description">A Token User token (R12 and later).</para></summary>
    [Parameter(Mandatory = true, ParameterSetName = TokenUserSet)]
    public SecureString? TokenUser { get; set; }

    /// <summary><para type="description">OAuth 2.0 client credentials (R12 and later): the client id as the user name and the secret as the password. No server session is left behind.</para></summary>
    [Parameter(Mandatory = true, ParameterSetName = ClientSet)]
    public PSCredential ClientCredential { get; set; } = PSCredential.Empty;

    /// <summary><para type="description">The tenant to work in, by name or id.</para></summary>
    [Parameter]
    public string? Tenant { get; set; }

    /// <summary><para type="description">The domain to work in, by name or id.</para></summary>
    [Parameter]
    public string? Domain { get; set; }

    /// <summary><para type="description">The release family, when it should not be asked of the server.</para></summary>
    [Parameter]
    public NetBrainServiceVersion? ServiceVersion { get; set; }

    /// <summary><para type="description">The connection's name; the server's host name when left out.</para></summary>
    [Parameter]
    public string? Name { get; set; }

    /// <summary><para type="description">The port, when not in -Server.</para></summary>
    [Parameter]
    [ValidateRange(1, 65535)]
    public int Port { get; set; }

    /// <summary><para type="description">The scheme, when not in -Server.</para></summary>
    [Parameter]
    [ValidateSet("Http", "Https")]
    public string? Scheme { get; set; }

    /// <summary><para type="description">Each command signs in at its start and out at its end: no NetBrain session outlives a command, at the cost of a sign-in per command.</para></summary>
    [Parameter]
    public SwitchParameter SessionPerCommand { get; set; }

    /// <summary><para type="description">Accepts the server's certificate without validating it (a lab server only).</para></summary>
    [Parameter]
    public SwitchParameter SkipCertificateCheck { get; set; }

    /// <summary><para type="description">The older spelling of -SkipCertificateCheck: -CertValidation $false.</para></summary>
    [Parameter(DontShow = true)]
    public bool CertValidation { get; set; } = true;

    /// <summary><para type="description">Allows the credential over plain http to another machine.</para></summary>
    [Parameter]
    public SwitchParameter AllowUnencryptedCredential { get; set; }

    /// <summary><para type="description">Keeps the current connection current.</para></summary>
    [Parameter]
    public SwitchParameter NoDefault { get; set; }

    /// <summary><para type="description">Accepted for scripts written for New-NBSession; a new connection is current unless -NoDefault.</para></summary>
    [Parameter(DontShow = true)]
    public SwitchParameter Default { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        Uri endpoint;
        try
        {
            endpoint = Endpoint(Server, Scheme, Port);
        }
        catch (UriFormatException e)
        {
            ThrowTerminatingError(new ErrorRecord(new PSArgumentException("'" + Server + "' is not a server address: " + e.Message, e), "ServerNotAnAddress", ErrorCategory.InvalidArgument, Server));
            return;
        }
        NetBrainClientBuilder builder = NetBrainClient.CreateBuilder()
            .WithEndpoint(endpoint)
            .UseLogging(s_logging)
            .WithApplicationName("Community.NetBrain.PowerShell");
        string signedInAs;
        switch (ParameterSetName)
        {
            case TokenUserSet:
                builder.WithTokenUser(new NetworkCredential(string.Empty, TokenUser).Password);
                signedInAs = "token user";
                break;
            case ClientSet:
                builder.WithClientSecret(ClientCredential.UserName, ClientCredential.GetNetworkCredential().Password);
                signedInAs = "OAuth client " + ClientCredential.UserName;
                break;
            default:
                builder.WithLogin(Credential.UserName, Credential.GetNetworkCredential().Password, AuthenticationServer);
                signedInAs = Credential.UserName;
                break;
        }
        if (Domain is not null && Tenant is null)
        {
            ThrowTerminatingError(new ErrorRecord(new PSArgumentException("-Domain needs -Tenant: a domain is named within its tenant."), "DomainWithoutTenant", ErrorCategory.InvalidArgument, Domain));
        }
        if (Tenant is not null) builder.WithDomain(Tenant, Domain);
        if (ServiceVersion is { } version) builder.WithServiceVersion(version);
        if (SkipCertificateCheck || !CertValidation) builder.SkipCertificateCheck();
        if (AllowUnencryptedCredential) builder.AllowUnencryptedCredentials();
        NetBrainClient client;
        try
        {
            client = builder.Build();
        }
        catch (InvalidOperationException e)
        {
            // Such as a credential that would travel over http without -AllowUnencryptedCredential.
            ThrowTerminatingError(new ErrorRecord(e, "ConnectionRefused", ErrorCategory.InvalidOperation, endpoint));
            return;
        }
        NetBrainService? service = null;
        bool connected = TryRun(async ct =>
        {
            // Proves the credential and the working domain now, rather than on the first command.
            await client.GetProductVersionAsync(ct).ConfigureAwait(false);
            service = await client.GetServiceAsync(ct).ConfigureAwait(false);
            if (SessionPerCommand) await client.SignOutAsync(ct).ConfigureAwait(false);
        }, endpoint);
        if (!connected || service is null)
        {
            client.Dispose();
            return;
        }
        NetBrainConnection connection = new(Name ?? endpoint.Host, client, service, signedInAs, SessionPerCommand);
        if (Context.Add(connection, makeCurrent: !NoDefault) is { } replaced) _ = TryRun(replaced.CloseAsync, replaced);
        WriteObject(connection);
    }

    /// <summary>The server's address from -Server, -Scheme and -Port.</summary>
    internal static Uri Endpoint(string address, string? scheme, int port)
    {
        Uri server = new(address.Contains("://", StringComparison.Ordinal) ? address : (string.Equals(scheme, "Http", StringComparison.OrdinalIgnoreCase) ? "http://" : "https://") + address);
        if (port <= 0 && scheme is null) return server;
        UriBuilder builder = new(server);
        if (scheme is not null)
        {
            builder.Scheme = string.Equals(scheme, "Http", StringComparison.OrdinalIgnoreCase) ? Uri.UriSchemeHttp : Uri.UriSchemeHttps;
            // The old scheme's default port is not the new one's: https://host -Scheme Http is http://host, not http://host:443.
            if (server.IsDefaultPort) builder.Port = -1;
        }
        if (port > 0) builder.Port = port;
        return builder.Uri;
    }
}
