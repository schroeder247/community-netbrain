<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0 -->
# Security Policy

Community NetBrain, the .NET SDK and the PowerShell module, is an unofficial, community-maintained project, and
NetBrain Technologies, Inc. does not support it. Provided "as is", without warranty of any kind: use at your own risk.
This project is not affiliated with, endorsed by or sponsored by NetBrain Technologies, Inc. NetBrain is a trademark of
NetBrain Technologies, Inc. This policy covers vulnerabilities in this project's code itself, not in NetBrain's products.

## Supported versions

The project is in alpha. Security fixes go to `main` and ship in the next pre-release; older pre-releases are not
maintained.

| Version       | Supported          |
| ------------- | ------------------ |
| 0.1.0-alpha.x | :white_check_mark: |

## Reporting a vulnerability

**Do not open a public issue for a security vulnerability.**

Report privately through **GitHub Private Vulnerability Reporting**: the repository's **Security** tab, **Report a
vulnerability**, or <https://github.com/schroeder247/community-netbrain/security/advisories/new>. Only the maintainer
sees the report.

Please include the affected component (SDK or PowerShell module), the version and platform, the NetBrain release it was
seen against, and a description of the impact with, where possible, a minimal reproduction.

The project has one maintainer, so responses are best effort: expect an acknowledgement within about a week. A fix
ships in the next release, and a reporter who wants to be named is credited in its changelog entry.

Out of scope: vulnerabilities in NetBrain's own products (report those to NetBrain), and operator choices the SDK warns
about, such as `SkipCertificateCheck` or `AllowUnencryptedCredentials`.

## What the SDK and module protect

- **Secrets.** Passwords, tokens, client secrets, seed credentials and SNMP communities are never logged, never part of
  an exception message and never printed by `ToString`. The module takes them only as `PSCredential` or `SecureString`.
- **Transport.** A credential is refused over plain `http` to another machine unless `AllowUnencryptedCredentials` is
  set. `SkipCertificateCheck` (or `-CertValidation $false`) disables TLS validation for a lab server only, and logs a
  warning when the client is built.
- **Sessions.** Sessions are signed out on dispose, disconnect, module removal and process exit; a killed process
  cannot sign out, so prefer `-SessionPerCommand` or OAuth client credentials for unattended jobs.
- **Writes are not retried.** Only reads (GET) are retried after a transient failure.

## Handling secrets

When reporting, **do not include real credentials, tokens, SNMP communities or server names** in your report or in
any attached capture. Redact them; a description of the field that leaked is enough.
