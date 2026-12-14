// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Collections;
using System.Globalization;
using System.Management.Automation;
using System.Net;
using System.Security;
using Community.NetBrain.Services;
using Community.NetBrain.TafLite;

namespace Community.NetBrain.PowerShell;

/// <summary>The base of the TAF Lite commands: the R12 or later service they need, and the pieces of their requests.</summary>
public abstract class NetBrainTafLiteCmdlet : NetBrainServerCmdlet
{
    private protected NetBrainTafLiteCmdlet()
    {
    }

    /// <summary>Answers the TAF Lite calls, or writes that the server's release is older than R12.</summary>
    private protected NetBrainTafLiteClient? Lite(string what) => Require<NetBrainR12Service>(what)?.TafLite;

    /// <summary>Answers a secure string's text, for the request body only.</summary>
    private protected static string Plain(SecureString secret) => new NetworkCredential(string.Empty, secret).Password;

    /// <summary>Turns a hashtable of column names and values into text pairs.</summary>
    private protected static Dictionary<string, string> Pairs(IDictionary? table)
    {
        Dictionary<string, string> pairs = new(StringComparer.Ordinal);
        if (table is null) return pairs;
        foreach (DictionaryEntry entry in table)
            pairs[Convert.ToString(entry.Key, CultureInfo.InvariantCulture) ?? string.Empty] = Convert.ToString(entry.Value is PSObject o ? o.BaseObject : entry.Value, CultureInfo.InvariantCulture) ?? string.Empty;
        return pairs;
    }
}
