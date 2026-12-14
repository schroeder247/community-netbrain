<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. If a copy of the MPL was not distributed with this
file, You can obtain one at https://mozilla.org/MPL/2.0/.
SPDX-FileCopyrightText: 2026 Community NetBrain contributors
SPDX-License-Identifier: MPL-2.0 -->
# Security

## Reporting

Report a vulnerability privately to the repository's owner; do not open a public issue.

## What the SDK and module protect

- **Secrets.** Passwords, tokens, client secrets, seed credentials and SNMP communities are never logged, never part of
  an exception message and never printed by `ToString`. The module takes them only as `PSCredential` or `SecureString`.
- **Transport.** A credential is refused over plain `http` to another machine unless `AllowUnencryptedCredentials` is
  set. `SkipCertificateCheck` (or `-CertValidation $false`) disables TLS validation for a lab server only, and logs a
  warning when the client is built.
- **Sessions.** Sessions are signed out on dispose, disconnect, module removal and process exit; a killed process
  cannot sign out, so prefer `-SessionPerCommand` or OAuth client credentials for unattended jobs.
- **Writes are not retried.** Only reads (GET) are retried after a transient failure.
