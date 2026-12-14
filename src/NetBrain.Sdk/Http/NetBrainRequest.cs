// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Globalization;
using System.Text;
using System.Text.Json.Serialization.Metadata;

namespace Community.NetBrain.Http;

/// <summary>
/// Describes one call: the method, the endpoint as NetBrain's template (<c>/V1/CMDB/Discovery/Tasks/{task}/Run</c>), the
/// values of its path parameters, its query and its body. The body is written anew for each attempt.
/// </summary>
internal sealed class NetBrainRequest
{
    private readonly Dictionary<string, string> _route = new(StringComparer.Ordinal);
    private readonly List<KeyValuePair<string, string>> _query = [];
    private Func<HttpContent>? _content;

    public NetBrainRequest(HttpMethod method, string template)
    {
        ArgumentNullException.ThrowIfNull(method);
        ArgumentException.ThrowIfNullOrWhiteSpace(template);
        Method = method;
        Template = template;
    }

    public HttpMethod Method { get; }

    /// <summary>Gets the endpoint template; what logs and traces name, never the values in it.</summary>
    public string Template { get; }

    public static NetBrainRequest Get(string template) => new(HttpMethod.Get, template);

    public static NetBrainRequest Post(string template) => new(HttpMethod.Post, template);

    public static NetBrainRequest Put(string template) => new(HttpMethod.Put, template);

    public static NetBrainRequest Delete(string template) => new(HttpMethod.Delete, template);

    /// <summary>Sets the value of the path parameter <c>{name}</c>; it is escaped as one path segment.</summary>
    public NetBrainRequest Route(string name, string value)
    {
        ArgumentException.ThrowIfNullOrEmpty(value);
        // Escaping leaves dots alone, and a URI resolves "." and ".." away: DELETE .../Columns/.. would reach the table.
        if (value is "." or "..") throw new ArgumentException("'" + value + "' cannot name anything in NetBrain: it would change which endpoint is called.", nameof(value));
        _route[name] = value;
        return this;
    }

    /// <summary>Adds a query parameter; a <see langword="null"/> value adds nothing.</summary>
    public NetBrainRequest Query(string name, string? value)
    {
        if (value is not null) _query.Add(new(name, value));
        return this;
    }

    /// <summary>Adds a query parameter; a <see langword="null"/> value adds nothing.</summary>
    public NetBrainRequest Query(string name, int? value) =>
        Query(name, value?.ToString(CultureInfo.InvariantCulture));

    /// <summary>Adds a Boolean query parameter as NetBrain spells it (<c>true</c>/<c>false</c>).</summary>
    public NetBrainRequest Query(string name, bool? value) =>
        Query(name, value switch { true => "true", false => "false", null => null });

    /// <summary>Adds one occurrence of the parameter per value (NetBrain refuses a JSON array in a query).</summary>
    public NetBrainRequest Query(string name, IEnumerable<string>? values)
    {
        if (values is null) return this;
        foreach (string value in values) _query.Add(new(name, value));
        return this;
    }

    /// <summary>Sets a JSON body, serialized by the source-generated contract.</summary>
    public NetBrainRequest Body<T>(T body, JsonTypeInfo<T> typeInfo)
    {
        ArgumentNullException.ThrowIfNull(typeInfo);
        _content = () => System.Net.Http.Json.JsonContent.Create(body, typeInfo);
        return this;
    }

    /// <summary>Sets a body of JSON text the caller wrote.</summary>
    public NetBrainRequest Json(string json)
    {
        ArgumentNullException.ThrowIfNull(json);
        _content = () => new StringContent(json, System.Text.Encoding.UTF8, "application/json");
        return this;
    }

    /// <summary>Sets an <c>application/x-www-form-urlencoded</c> body.</summary>
    public NetBrainRequest Form(IReadOnlyList<KeyValuePair<string, string>> fields)
    {
        _content = () => new FormUrlEncodedContent(fields);
        return this;
    }

    /// <summary>Gets a new body for one attempt, or <see langword="null"/>.</summary>
    public HttpContent? CreateContent() => _content?.Invoke();

    /// <summary>Answers the path with its parameters filled in and its query appended, relative to <c>/ServicesAPI/API</c>.</summary>
    public string BuildPath()
    {
        // Expanded by hand: .NET has no URI template type, and string.Format would bind by position and escape nothing.
        // Each value is escaped as one path segment, and a template parameter left without a value is an error.
        StringBuilder path = new(Template.Length + 32);
        int i = 0;
        while (i < Template.Length)
        {
            int open = Template.AsSpan(i).IndexOf('{');
            if (open >= 0) open += i;
            if (open < 0)
            {
                path.Append(Template, i, Template.Length - i);
                break;
            }
            int close = open + Template.AsSpan(open).IndexOf('}');
            path.Append(Template, i, open - i);
            string name = Template[(open + 1)..close];
            if (!_route.TryGetValue(name, out string? value))
                throw new InvalidOperationException("The path parameter {" + name + "} of " + Template + " has no value.");
            path.Append(Uri.EscapeDataString(value));
            i = close + 1;
        }
        for (int q = 0; q < _query.Count; q++)
        {
            path.Append(q == 0 ? '?' : '&');
            path.Append(Uri.EscapeDataString(_query[q].Key)).Append('=').Append(Uri.EscapeDataString(_query[q].Value));
        }
        return path.ToString();
    }
}
