// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using System.Text.Json;
using Community.NetBrain.Services;
using Community.NetBrain.TriggeredAutomation;

namespace Community.NetBrain.PowerShell;

/// <summary>The base of the Triggered Automation Framework (TAF) commands: where they work, and the R11 or later service they need.</summary>
public abstract class NetBrainTafCmdlet : NetBrainServerCmdlet
{
    private protected NetBrainTafCmdlet()
    {
    }

    /// <summary><para type="description">The third-party scope, as Domain Mapping in System Management names it; NetBrain needs it, or -TenantId and -DomainId, when it has more than one domain.</para></summary>
    [Parameter]
    public string? Scope { get; set; }

    /// <summary><para type="description">The tenant's id.</para></summary>
    [Parameter]
    public string? TenantId { get; set; }

    /// <summary><para type="description">The domain's id.</para></summary>
    [Parameter]
    public string? DomainId { get; set; }

    /// <summary>Gets where the call works, or <see langword="null"/> for NetBrain's only domain.</summary>
    private protected NetBrainTafDomain? Domain =>
        Scope is null && TenantId is null && DomainId is null ? null : new() { Scope = Scope, TenantId = TenantId, DomainId = DomainId };

    /// <summary>Answers the TAF calls, or writes that the server's release is older than R10.1.</summary>
    private protected NetBrainTriggeredAutomationClient? Taf(string what) => Require<NetBrainR11Service>(what)?.TriggeredAutomation;

    /// <summary>Reads -Data as a JSON object, or writes why it is not one.</summary>
    private protected bool TryData(object data, out JsonElement element)
    {
        try
        {
            element = NetBrainPowerShellJson.ToJsonObject(data, "Data");
            return true;
        }
        catch (PSArgumentException e)
        {
            WriteError(new ErrorRecord(e, "DataNotObject", ErrorCategory.InvalidArgument, data));
            element = default;
            return false;
        }
    }

    /// <summary>Turns a hashtable of names and values into text pairs, or <see langword="null"/>.</summary>
    private protected static Dictionary<string, string>? Pairs(System.Collections.IDictionary? table)
    {
        if (table is null) return null;
        Dictionary<string, string> pairs = new(StringComparer.Ordinal);
        foreach (System.Collections.DictionaryEntry entry in table)
            pairs[Convert.ToString(entry.Key, System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty] = Convert.ToString(entry.Value is PSObject o ? o.BaseObject : entry.Value, System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty;
        return pairs;
    }
}
