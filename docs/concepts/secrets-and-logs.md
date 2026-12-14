<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0 -->
# Secrets and logs

A password, token, client secret or community string enters the SDK or module in one way only, and leaves in none.

- **In C#**, secrets enter through the client builder (`WithLogin`, `WithTokenUser`, `WithClientSecret`), and the
  builder refuses to send them over plain HTTP to anything but the local machine unless you call
  `AllowUnencryptedCredentials`.
- **In PowerShell**, secrets are taken only as a `PSCredential` or `SecureString`, never as plain text parameters.
- **Records** that hold a secret leave it out of their text, so printing one does not print the secret.
- **Logs** never carry a token, a password, a secret or a request or reply body, at any level. The
  [log events](../reference/log-events.md) page lists every event by id.

For scheduled jobs, keep the secret in a vault. `Export-Clixml` encrypts a saved credential on Windows only; on Linux
and macOS it is plain text.

- Lessons: [3. Change things safely](../learn/powershell/03-change-safely.md),
  [5. Automate](../learn/powershell/05-automate.md), [5. In an application](../learn/dotnet/05-in-an-application.md)
- Guide: [Log and diagnose](../guides/dotnet/logging.md)
