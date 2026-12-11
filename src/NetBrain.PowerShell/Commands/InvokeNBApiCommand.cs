// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Collections;
using System.Globalization;
using System.Management.Automation;
using System.Text.Json.Nodes;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Calls any NetBrain endpoint and writes the reply as objects.</para>
/// <para type="description">The way to every endpoint the module has no command for yet (Get-NBApiEndpoint lists them). The call is checked against the endpoint catalog and refused when the server's release family does not document it; NetBrain's status code is checked on the reply.</para>
/// </summary>
[Cmdlet(VerbsLifecycle.Invoke, "NBApi", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Low)]
[OutputType(typeof(PSObject))]
public sealed class InvokeNBApiCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The path under /ServicesAPI/API, such as /V1/CMDB/Sites/ChildSites.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    public string Path { get; set; } = string.Empty;

    /// <summary><para type="description">The HTTP method.</para></summary>
    [Parameter(Position = 1, ValueFromPipelineByPropertyName = true)]
    [ValidateSet("GET", "POST", "PUT", "DELETE", "PATCH")]
    public string Method { get; set; } = "GET";

    /// <summary><para type="description">Query parameters; an array value repeats the parameter.</para></summary>
    [Parameter]
    public Hashtable? Query { get; set; }

    /// <summary><para type="description">The body: a hashtable, an object or JSON text.</para></summary>
    [Parameter]
    public object? Body { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        string method = Method.ToUpperInvariant();
        if (method != "GET" && !ShouldProcess(Path, method)) return;
        List<KeyValuePair<string, string>> query = [];
        foreach (DictionaryEntry entry in Query ?? [])
        {
            string name = Convert.ToString(entry.Key, CultureInfo.InvariantCulture)!;
            object? value = entry.Value is PSObject wrapped ? wrapped.BaseObject : entry.Value;
            IEnumerable values = value is IEnumerable many and not string ? many : new[] { value };
            foreach (object? item in values) query.Add(new(name, Convert.ToString(item is PSObject p ? p.BaseObject : item, CultureInfo.InvariantCulture) ?? string.Empty));
        }
        JsonNode? body = Body switch
        {
            null => null,
            string text => JsonNode.Parse(text),
            PSObject { BaseObject: string text } => JsonNode.Parse(text),
            var value => JsonNode.Parse(NetBrainPowerShellJson.ToJson(value)),
        };
        _ = TryWrite(async ct => NetBrainPowerShellJson.ToPowerShell(await Service.SendAsync(new HttpMethod(method), Path, query, body, ct).ConfigureAwait(false)), Path);
    }
}
