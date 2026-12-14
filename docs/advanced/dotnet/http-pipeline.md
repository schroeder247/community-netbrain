<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0 -->
# Concurrency, lifetime and the HTTP pipeline

## One client per server, shared

A `NetBrainClient` is safe to use from many threads at once, and should live as long as your application talks to
that server. Concurrent calls share one session; when several calls need a sign-in at the same moment, one sign-in
is made and all of them wait for it.

[!code-csharp[](../../../samples/NetBrain.Samples/Advanced.cs#concurrent)]

Bound the parallelism, as above: NetBrain is one server, and a few concurrent calls usually finish sooner than many.
Pass a `CancellationToken` to every call; a deadline from a `CancellationTokenSource` bounds the whole job.

Dispose the client when you are done (`await using`, or let the container do it): disposing signs out.

## Several servers

Register one client per server, by key, and inject the one you need:

[!code-csharp[](../../../samples/NetBrain.Samples/Advanced.cs#keyed)]

## Retries and timeouts

The SDK sends through `IHttpClientFactory` with a resilience pipeline of its own:

- **Retries** with exponential back-off and jitter, starting at one second, up to `WithMaxRetries` times, for **reads
  only** (HTTP GET) and only on transient failures. A write is never retried, since it may already have happened.
- **A timeout per attempt** of `WithTimeout`. The `HttpClient`'s own timeout is turned off, so it cannot cut the
  retries short.
- **No header logging** from the HTTP factory, since NetBrain's token travels in a header. The SDK's own log events
  never hold a token.

## Proxies and handlers of your own

`ConfigureHttpClientBuilder` gives you the `IHttpClientBuilder` after the SDK has set it up:

[!code-csharp[](../../../samples/NetBrain.Samples/Advanced.cs#proxy)]

[!code-csharp[](../../../samples/NetBrain.Samples/Advanced.cs#handler)]

Prefer changing the SDK's primary handler, as above, to replacing it: it is a `SocketsHttpHandler` with pooled
connections recycled every few minutes, and it carries `SkipCertificateCheck` when that is set. A handler you add
with `AddHttpMessageHandler` runs inside the retry and timeout, so it sees each attempt. A test can swap in a fake
server with `ConfigurePrimaryHttpMessageHandler`.

## Tracing

The SDK starts one `Activity` per NetBrain call on the source `Community.NetBrain.Api`, named by the endpoint
template (`NetBrain`, the HTTP method and the path NetBrain documents), with the tags `http.request.method`, `url.template`,
`http.response.status_code` and `netbrain.status_code`. A refusal sets the span's status to error.

[!code-csharp[](../../../samples/NetBrain.Samples/Advanced.cs#tracing)]

With OpenTelemetry, add the source to your tracer provider (`AddSource("Community.NetBrain.*")`) and the spans join
your application's traces. Logging is covered in [Log and diagnose](../../guides/dotnet/logging.md).
