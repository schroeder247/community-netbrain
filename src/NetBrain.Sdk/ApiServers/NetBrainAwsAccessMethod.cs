// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.ApiServers;

/// <summary>How NetBrain reaches an AWS account (<c>AccessMethod</c>).</summary>
public enum NetBrainAwsAccessMethod
{
    /// <summary>With an access key id and secret access key (<c>KeyBased</c>).</summary>
    KeyBased,

    /// <summary>By assuming a role, with its external id (<c>RoleBased</c>).</summary>
    RoleBased,
}
