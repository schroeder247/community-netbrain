// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain;

/// <summary>
/// The exception thrown when a call needs a NetBrain release family the server is not on: a newer service than the
/// server's, or an endpoint its family does not document. Thrown before anything is sent.
/// </summary>
public sealed class NetBrainVersionException : NotSupportedException
{
    /// <summary>Initializes a new instance with a generic message.</summary>
    public NetBrainVersionException()
        : base("The NetBrain server's release does not offer this call.")
    {
    }

    /// <summary>Initializes a new instance with <paramref name="message"/>.</summary>
    /// <param name="message">The message.</param>
    public NetBrainVersionException(string message)
        : base(message)
    {
    }

    /// <summary>Initializes a new instance with <paramref name="message"/> and the exception that caused it.</summary>
    /// <param name="message">The message.</param>
    /// <param name="innerException">The cause.</param>
    public NetBrainVersionException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
