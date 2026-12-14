// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain;

/// <summary>
/// The exception thrown when something named by the caller, such as the tenant or domain to work in, is not among what
/// the server lists for this user.
/// </summary>
public sealed class NetBrainNotFoundException : KeyNotFoundException
{
    /// <summary>Initializes a new instance with a generic message.</summary>
    public NetBrainNotFoundException()
        : base("NetBrain does not list what was named.")
    {
    }

    /// <summary>Initializes a new instance with <paramref name="message"/>.</summary>
    /// <param name="message">The message.</param>
    public NetBrainNotFoundException(string message)
        : base(message)
    {
    }

    /// <summary>Initializes a new instance with <paramref name="message"/> and the exception that caused it.</summary>
    /// <param name="message">The message.</param>
    /// <param name="innerException">The cause.</param>
    public NetBrainNotFoundException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
