<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. If a copy of the MPL was not distributed with this
file, You can obtain one at https://mozilla.org/MPL/2.0/.
SPDX-FileCopyrightText: 2026 Community NetBrain contributors
SPDX-License-Identifier: MPL-2.0 -->
# Log and diagnose

The SDK logs through `Microsoft.Extensions.Logging` under the category `Community.NetBrain`, every event with a fixed
id. It never logs a token, a password, a secret or a request or reply body.

## Turn it on

[!code-csharp[](../../../samples/NetBrain.Samples/Production.cs#logging)]

With dependency injection, `AddNetBrainClient` uses the container's logging, and the usual configuration filters it:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Warning",
      "Community.NetBrain": "Information"
    }
  }
}
```

## What each level shows

- **Information**: sign-ins, sign-outs, a session signed in again, the working domain, a call moved to another path.
- **Debug**: every call by endpoint, with its HTTP status, NetBrain's status code and how long it took.
- **Warning**: problems such as a refusal or a certificate that is not validated.

The [log events](../../reference/log-events.md) page lists every event by id, for alerts and queries. Metrics and
traces are in [Run in a host](host.md).

## A refusal

`NetBrainApiException` carries what you need to report one: NetBrain's `StatusCode` and `StatusDescription`, the
`HttpStatus`, the call's `Method` and `Path`, and its `Kind`.
