// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using Microsoft.Extensions.Logging;

namespace Community.NetBrain.Http;

/// <summary>
/// The SDK's log events, ids 1000–1999. A message names endpoints by template, users by name and servers by address;
/// it never carries a token, a password, a secret or a request or reply body (seed credentials and SNMP communities
/// travel in bodies).
/// </summary>
internal static partial class NetBrainLog
{
    [LoggerMessage(1000, LogLevel.Debug, "Sending {Method} {Endpoint}")]
    public static partial void Sending(ILogger logger, string method, string endpoint);

    [LoggerMessage(1001, LogLevel.Debug, "{Method} {Endpoint} answered HTTP {HttpStatus}, NetBrain status {StatusCode}, in {ElapsedMilliseconds} ms")]
    public static partial void Answered(ILogger logger, string method, string endpoint, int httpStatus, int statusCode, long elapsedMilliseconds);

    [LoggerMessage(1002, LogLevel.Warning, "NetBrain refused {Method} {Endpoint}: {StatusCode} {StatusDescription} ({Kind})")]
    public static partial void Refused(ILogger logger, string method, string endpoint, int statusCode, string? statusDescription, NetBrainApiErrorKind kind);

    [LoggerMessage(1003, LogLevel.Information, "Signed in to {Server} with a {CredentialKind}")]
    public static partial void SignedIn(ILogger logger, string server, string credentialKind);

    [LoggerMessage(1004, LogLevel.Information, "Signed out of {Server}")]
    public static partial void SignedOut(ILogger logger, string server);

    [LoggerMessage(1005, LogLevel.Information, "NetBrain ended the session on {Server} ({StatusCode}); signing in again")]
    public static partial void SessionEnded(ILogger logger, string server, int statusCode);

    [LoggerMessage(1006, LogLevel.Information, "Working in tenant {TenantId}, domain {DomainId}")]
    public static partial void WorkingDomain(ILogger logger, string tenantId, string? domainId);

    [LoggerMessage(1007, LogLevel.Warning, "The TLS certificate of {Server} is not validated (SkipCertificateCheck): anyone on the path can read the credential")]
    public static partial void CertificateNotValidated(ILogger logger, string server);

    [LoggerMessage(1008, LogLevel.Information, "{Server} runs NetBrain {ProductVersion}: the {ServiceVersion} service")]
    public static partial void ServiceVersion(ILogger logger, string server, string productVersion, NetBrainServiceVersion serviceVersion);

    [LoggerMessage(1009, LogLevel.Warning, "Signing out of {Server} failed: {Reason}")]
    public static partial void SignOutFailed(ILogger logger, string server, string reason);

    [LoggerMessage(1010, LogLevel.Debug, "Discovery task {Task} is {Status}")]
    public static partial void TaskPolled(ILogger logger, string task, string status);

    [LoggerMessage(1011, LogLevel.Debug, "{Method} {Path} is not in the endpoint catalog; sent without a version check")]
    public static partial void Uncatalogued(ILogger logger, string method, string path);

    [LoggerMessage(1012, LogLevel.Information, "{Server} does not serve Get Product Version, which NetBrain documents from 8.02 on: taking it for 7.1 to 8.01, the {ServiceVersion} service (WithServiceVersion pins another)")]
    public static partial void ServiceVersionAssumed(ILogger logger, string server, NetBrainServiceVersion serviceVersion);

    [LoggerMessage(1013, LogLevel.Warning, "{Method} {Path} is documented from {Since}, not on the server's {ProductVersion}: refused before sending")]
    public static partial void ReleaseRefused(ILogger logger, string method, string path, string since, string productVersion);
}
