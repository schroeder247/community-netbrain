<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0 -->
# FAQ

## About the project

**Is this an official NetBrain product?**
No. It is a community project, not affiliated with, endorsed by or sponsored by NetBrain Technologies, Inc. NetBrain
support does not cover it; ask in this repository's [Issues](https://github.com/schroeder247/community-netbrain/issues).

**Is it ready for production?**
Not yet. It is in alpha (0.1.0-alpha.1): the API may change between alpha releases, and it is provided as is. Use it
against a lab server or a lab domain first. See [licence, trademarks and warranty](../docs/LEGAL.md).

**Is it on NuGet or the PowerShell Gallery?**
Not yet. Build it from source as [Install](../docs/start/install.md) describes; it takes a few minutes.

**Which should I use, the module or the SDK?**
The module if you work in a shell or write scripts; the SDK if you write C# applications or services. The module is
built on the SDK, so both reach the same endpoints in the same way.

## NetBrain releases

**Which NetBrain releases does it support?**
Every release from 7.1 to R13. The client asks the server which release it runs and sends each call in that release's
form. See [Release families](../docs/concepts/release-families.md).

**What happens if I call something my release does not have?**
The call is refused before anything is sent, with kind `NotSupported` and the release that added it. Every command's
synopsis also says when it arrived, such as "(R12.3 and later)".

**Can one script work against an 8.x server and an R13 server?**
Yes, for everything both releases document. See
[Scripts for several releases](../docs/advanced/powershell/several-releases.md) or
[Write for several releases](../docs/advanced/dotnet/release-families.md).

**An endpoint I need has no command or method. Can I still call it?**
Yes, with `Invoke-NBApi` or `SendAsync`, checked against your release first. See
[The endpoint catalog](../docs/concepts/endpoint-catalog.md).

## Sign-in and sessions

**How many NetBrain sessions does it use?**
One per connection or client, however many calls run at once. It signs out on `Disconnect-NBServer`, on disposal,
and when PowerShell exits. See [Sessions and sign-in](../docs/concepts/sessions.md).

**How do I run a job without a person typing a password?**
On R12 and later, use OAuth client credentials (`Connect-NBServer -ClientCredential`, `WithClientSecret`) or a Token
User. Otherwise store the account in a vault and add `-SessionPerCommand`. See
[Lesson 5: Automate](../docs/learn/powershell/05-automate.md) and the
[nightly inventory tutorial](Tutorial-Nightly-Inventory-PowerShell).

**Are passwords or tokens ever logged?**
No. Passwords are taken only as `SecureString` or `PSCredential`, and tokens, passwords and request bodies are never
written to a log. See [Secrets and logs](../docs/concepts/secrets-and-logs.md).

## Using it

**Why does a filter sometimes return devices more slowly than I expect?**
NetBrain filters only by the attributes it can match; anything else is filtered after each page arrives. See
[Reading, filtering and paging](../docs/concepts/reading-and-paging.md) and [LINQ and the server](../docs/advanced/dotnet/linq.md).

**How do I test my code without a NetBrain server?**
The SDK's clients are designed to be replaced in tests. See [Test code that uses the SDK](../docs/guides/dotnet/testing.md).

**Something does not work. Where do I start?**
[Troubleshooting](Troubleshooting).

**I found a mistake in NetBrain's own API documentation.**
The project tracks them: see [Defects in NetBrain's documentation](../docs/upstream-defects.md). If yours is not listed,
open an issue.
