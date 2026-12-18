// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Globalization;
using System.Text.Json;

namespace Community.NetBrain;

/// <summary>
/// The one exception for a request NetBrain refuses: its reply carried a status code other than 790200, or an HTTP
/// error; or the SDK refused it first because the server's release lacks the call (<see cref="NetBrainApiErrorKind.NotSupported"/>)
/// or a name matched nothing (<see cref="NetBrainApiErrorKind.NotFound"/>). Branch on <see cref="Kind"/>. Failures to
/// reach the server stay the BCL's own (<see cref="HttpRequestException"/>, <see cref="TimeoutException"/>).
/// </summary>
public sealed class NetBrainApiException : Exception
{
    /// <summary>Initializes a new instance with a generic message.</summary>
    public NetBrainApiException()
        : base("NetBrain refused the request.")
    {
    }

    /// <summary>Initializes a new instance with <paramref name="message"/>.</summary>
    /// <param name="message">The message.</param>
    public NetBrainApiException(string message)
        : base(message)
    {
    }

    /// <summary>Initializes a new instance with <paramref name="message"/> and the exception that caused it.</summary>
    /// <param name="message">The message.</param>
    /// <param name="innerException">The cause.</param>
    public NetBrainApiException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    /// <summary>
    /// Initializes a new instance of a class of refusal that was decided here, before or without NetBrain's answer: a
    /// call the server's release lacks (<see cref="NetBrainApiErrorKind.NotSupported"/>), or a name that matches nothing
    /// (<see cref="NetBrainApiErrorKind.NotFound"/>).
    /// </summary>
    /// <param name="kind">The refusal's class.</param>
    /// <param name="message">The message.</param>
    public NetBrainApiException(NetBrainApiErrorKind kind, string message)
        : base(message) => _kind = kind;

    /// <summary>Initializes a new instance for a refusal NetBrain answered.</summary>
    /// <param name="message">The message.</param>
    /// <param name="statusCode">NetBrain's status code, such as 791006.</param>
    /// <param name="statusDescription">NetBrain's explanation.</param>
    /// <param name="httpStatus">The HTTP status of the reply.</param>
    /// <param name="method">The HTTP method of the request.</param>
    /// <param name="path">The endpoint, as its template (<c>/V1/CMDB/Discovery/Tasks/{task}/Run</c>).</param>
    public NetBrainApiException(string message, int statusCode, string? statusDescription, int httpStatus, string? method, string? path)
        : base(message)
    {
        StatusCode = statusCode;
        StatusDescription = statusDescription;
        HttpStatus = httpStatus;
        Method = method;
        Path = path;
    }

    /// <summary>Gets NetBrain's status code, or 0 when the reply carried none.</summary>
    public int StatusCode { get; }

    /// <summary>Gets NetBrain's explanation of the status code.</summary>
    public string? StatusDescription { get; }

    /// <summary>Gets the HTTP status of the reply.</summary>
    public int HttpStatus { get; }

    /// <summary>Gets the HTTP method of the refused request.</summary>
    public string? Method { get; }

    /// <summary>Gets the endpoint template of the refused request.</summary>
    public string? Path { get; }

    private readonly NetBrainApiErrorKind? _kind;

    private IReadOnlyDictionary<string, JsonElement>? _rest;

    /// <summary>Gets the refusal's other fields, beside <c>statusCode</c> and <c>statusDescription</c>, as NetBrain sent them.</summary>
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties => _rest ?? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty;

    /// <summary>
    /// Gets the id of the task that is already running, when a <see cref="NetBrainApiErrorKind.Busy"/> refusal (794001) names
    /// it (<c>runningTaskId</c>, R13), so the caller can wait on that task instead of failing.
    /// </summary>
    public string? RunningTaskId =>
        AdditionalProperties.TryGetValue("runningTaskId", out JsonElement id) && id.ValueKind == JsonValueKind.String && id.GetString() is { Length: > 0 } text ? text : null;

    /// <summary>Gets the refusal's class.</summary>
    public NetBrainApiErrorKind Kind => _kind ?? Classify(StatusCode, HttpStatus);

    private NetBrainApiException(string message, NetBrainApiErrorKind kind, string method, string path)
        : this(message, 0, null, 0, method, path) => _kind = kind;

    /// <summary>Creates the exception for a call refused here, before it was sent, because the server's release lacks it.</summary>
    internal static NetBrainApiException NotSupported(string method, string path, string message) =>
        new(message, NetBrainApiErrorKind.NotSupported, method, path);

    /// <summary>Creates the exception for a refusal.</summary>
    internal static NetBrainApiException Refused(int statusCode, string? statusDescription, int httpStatus, string method, string path, IReadOnlyDictionary<string, JsonElement>? rest = null)
    {
        string what = statusCode != 0
            ? string.Create(CultureInfo.InvariantCulture, $"NetBrain refused {method} {path}: {statusCode} {statusDescription}")
            : string.Create(CultureInfo.InvariantCulture, $"NetBrain answered {method} {path} with HTTP {httpStatus}.");
        return new NetBrainApiException(what.TrimEnd(), statusCode, statusDescription, httpStatus, method, path) { _rest = rest is { Count: > 0 } ? rest : null };
    }

    /// <summary>The fields of a reply beside its status, for <see cref="AdditionalProperties"/>.</summary>
    internal static IReadOnlyDictionary<string, JsonElement>? RestOf(JsonElement reply)
    {
        if (reply.ValueKind != JsonValueKind.Object) return null;
        Dictionary<string, JsonElement>? rest = null;
        foreach (JsonProperty field in reply.EnumerateObject())
        {
            if (field.NameEquals("statusCode") || field.NameEquals("statusDescription")) continue;
            (rest ??= new(StringComparer.Ordinal))[field.Name] = field.Value.Clone();
        }
        return rest;
    }

    internal static NetBrainApiErrorKind Classify(int statusCode, int httpStatus) => statusCode switch
    {
        791000 or 791001 or 791002 or 791009 or 795011 or (>= 792000 and < 793000) => NetBrainApiErrorKind.Validation,
        791006 or 793404 or 794004 => NetBrainApiErrorKind.NotFound,
        791007 => NetBrainApiErrorKind.AlreadyExists,
        795000 => NetBrainApiErrorKind.LoginFailed,
        795001 or 795002 or 795004 or 795005 => NetBrainApiErrorKind.InvalidToken,
        795003 or 795026 or 799001 => NetBrainApiErrorKind.Permission,
        794001 => NetBrainApiErrorKind.Busy,
        790210 => NetBrainApiErrorKind.NotEnabled,
        793000 or 793001 => NetBrainApiErrorKind.ServerError,
        // No code, or one this SDK does not know: the HTTP status beside it, where NetBrain sent an error status, says more.
        _ => httpStatus switch
        {
            401 => NetBrainApiErrorKind.InvalidToken,
            403 => NetBrainApiErrorKind.Permission,
            404 => NetBrainApiErrorKind.NotFound,
            400 => NetBrainApiErrorKind.Validation,
            >= 500 => NetBrainApiErrorKind.ServerError,
            _ => NetBrainApiErrorKind.Unknown,
        },
    };
}
