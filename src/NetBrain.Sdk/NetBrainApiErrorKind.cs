// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain;

/// <summary>Classifies a refusal NetBrain answered, from its status code (<c>statusCode</c> in every reply).</summary>
public enum NetBrainApiErrorKind
{
    /// <summary>A code this SDK does not classify, beside an HTTP status that says no more.</summary>
    Unknown = 0,

    /// <summary>A parameter was missing or invalid (791000–791002, 791009, 792xxx), or a licence amount out of range (795011).</summary>
    Validation,

    /// <summary>What the request named does not exist (791006, 793404, 794004).</summary>
    NotFound,

    /// <summary>What the request would create already exists (791007).</summary>
    AlreadyExists,

    /// <summary>The user name or password was refused (795000).</summary>
    LoginFailed,

    /// <summary>The session token is invalid or has expired (795001–795002, 795004–795005); the client signs in again once.</summary>
    InvalidToken,

    /// <summary>The user lacks the permission (795003, 799001), or API access control does not grant the call (795026).</summary>
    Permission,

    /// <summary>Another task is already running (794001).</summary>
    Busy,

    /// <summary>The feature the request needs is not enabled on the server (790210).</summary>
    NotEnabled,

    /// <summary>The server failed (793000, 793001).</summary>
    ServerError,

    /// <summary>
    /// The server's release does not document the call, so it was refused before it was sent; the message names the
    /// first release that documents it.
    /// </summary>
    NotSupported,
}
