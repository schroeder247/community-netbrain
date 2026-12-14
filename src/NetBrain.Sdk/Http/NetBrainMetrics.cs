// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Diagnostics;
using System.Diagnostics.Metrics;

namespace Community.NetBrain.Http;

/// <summary>
/// The client's instruments on the meter <c>Community.NetBrain</c> (ADR 0009 §8), made through the container's
/// <see cref="IMeterFactory"/>. No tag holds a user, a token, a host name or a value from a reply.
/// </summary>
internal sealed class NetBrainMetrics
{
    /// <summary>The meter's name.</summary>
    public const string MeterName = "Community.NetBrain";

    private static readonly double[] s_buckets = [0.005, 0.01, 0.025, 0.05, 0.075, 0.1, 0.25, 0.5, 0.75, 1, 2.5, 5, 7.5, 10, 30, 60];

    private readonly Histogram<double>? _duration;
    private readonly Counter<long>? _signIns;
    private readonly UpDownCounter<long>? _sessions;

    [System.Diagnostics.CodeAnalysis.SuppressMessage("Reliability", "CA2000:Dispose objects before losing scope",
        Justification = "The IMeterFactory owns the meters it creates and disposes them with the container.")]
    public NetBrainMetrics(IMeterFactory? factory)
    {
        if (factory is null) return;
        Meter meter = factory.Create(MeterName, typeof(NetBrainMetrics).Assembly.GetName().Version?.ToString());
        _duration = meter.CreateHistogram("netbrain.client.request.duration", "s", "How long NetBrain took to answer a request, retries included.",
            advice: new InstrumentAdvice<double> { HistogramBucketBoundaries = s_buckets });
        _signIns = meter.CreateCounter<long>("netbrain.client.sign_ins", "{sign_in}", "Sign-ins to NetBrain, by credential kind and outcome.");
        _sessions = meter.CreateUpDownCounter<long>("netbrain.client.active_sessions", "{session}", "Login sessions this client holds open on NetBrain.");
    }

    /// <summary>Records a request's time; <paramref name="error"/> is the refusal's kind or the exception's type, or <see langword="null"/>.</summary>
    public void Request(NetBrainRequest request, TimeSpan elapsed, string? family, string? error)
    {
        if (_duration is null || !_duration.Enabled) return;
        TagList tags = new()
        {
            { "http.request.method", request.Method.Method },
            { "netbrain.endpoint", request.Template },
        };
        if (family is not null) tags.Add("netbrain.release_family", family);
        if (error is not null) tags.Add("error.type", error);
        _duration.Record(elapsed.TotalSeconds, tags);
    }

    /// <summary>Counts a sign-in.</summary>
    public void SignIn(NetBrainCredential credential, bool succeeded) => _signIns?.Add(1,
        new KeyValuePair<string, object?>("netbrain.credential", credential switch
        {
            NetBrainLoginCredential => "login",
            NetBrainTokenUserCredential => "token_user",
            NetBrainClientSecretCredential => "client_secret",
            _ => "other",
        }),
        new KeyValuePair<string, object?>("netbrain.outcome", succeeded ? "success" : "failure"));

    /// <summary>Counts a login session opened (+1) or ended (-1).</summary>
    public void Session(int change) => _sessions?.Add(change);

    /// <summary>The kind of a failure, as the <c>error.type</c> tag names it.</summary>
    public static string ErrorType(Exception failure) => failure switch
    {
        NetBrainApiException refused => refused.Kind.ToString(),
        TimeoutException => "timeout",
        OperationCanceledException => "canceled",
        _ => failure.GetType().FullName ?? "error",
    };
}
