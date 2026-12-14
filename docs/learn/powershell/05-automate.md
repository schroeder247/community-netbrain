<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0 -->
# 5. Automate

In this lesson you write a script that runs on a schedule with nobody at the keyboard: it signs in without a prompt,
leaves no session behind, stops at the first error and leaves a log you can read the next morning.

> [!NOTE]
> Writing C# instead? The same lesson for the SDK is [5. In an application](../dotnet/05-in-an-application.md).
> The ideas behind this lesson: [Sessions and sign-in](../../concepts/sessions.md), [Secrets and logs](../../concepts/secrets-and-logs.md), [The endpoint catalog](../../concepts/endpoint-catalog.md).

## Sign in without a person

On R12 and later, create an OAuth client in NetBrain (or a Token User) for the job, and keep its secret in a vault.
Microsoft's SecretManagement module reads it as a `PSCredential`:

```powershell
$client = Get-Secret -Name NetBrainJob   # Microsoft.PowerShell.SecretManagement
Connect-NBServer netbrain.example.com -ClientCredential $client -Tenant 'Initial Tenant' -Domain Production
```

OAuth client credentials leave no NetBrain session behind. With a user account instead, add `-SessionPerCommand`:
each command signs in and out, so a killed job leaves no session open.

`Export-Clixml` encrypts a saved credential on Windows only, for that user on that computer; on Linux and macOS it
stores the password as plain text. Prefer a vault.

## Stop at the first error, and log

```powershell
$ErrorActionPreference = 'Stop'
Start-Transcript ./logs/nightly-$(Get-Date -Format yyyyMMdd).log
try {
    Connect-NBServer netbrain.example.com -ClientCredential (Get-Secret -Name NetBrainJob) -Tenant 'Initial Tenant' -Domain Production -Verbose
    Start-NBDiscoveryTask 'Nightly core' -Wait -TimeoutSec 7200 | Export-Csv ./found.csv -NoTypeInformation
    Start-NBBenchmarkTask 'Daily benchmark' -Wait -TimeoutSec 7200
}
finally {
    Disconnect-NBServer
    Stop-Transcript
}
```

`-Verbose` logs each sign-in; `-Debug` adds every call by endpoint; a refusal is a warning as well as an error.
None of them ever logs a token, a password or a request body. The [log events](../../reference/log-events.md) page
lists every event by id.

## The endpoints without a command

The module has a command for every area NetBrain documents. For anything else, `Invoke-NBApi` calls an endpoint
directly, after checking that your server's release documents it:

```powershell
Get-NBApiEndpoint -Area 'Devices Management'
Invoke-NBApi /V1/CMDB/Devices/Attributes -Method PUT -Body @{ hostname = 'core1'; attributeName = 'contact'; attributeValue = 'NOC' }
```

## Exercises

1. Store a lab account in a SecretManagement vault and connect with it.
2. Write the script above for your lab, run it, and read the transcript.
3. Break it on purpose (a task name that does not exist) and check that it stops and still signs out.
4. Schedule it with Task Scheduler or cron.

## Check yourself

<details><summary>Why connect a scheduled job with OAuth client credentials or <code>-SessionPerCommand</code>?</summary>

A job can be killed before it signs out. OAuth client credentials create no session, and `-SessionPerCommand`
ends each session with its command, so nothing is left for NetBrain's idle timeout.
</details>

<details><summary>Why <code>try</code> / <code>finally</code> around the work?</summary>

`finally` runs whether the work succeeded or stopped on an error, so the script always signs out and closes its log.
</details>

You have finished the path. From here:

- the [how-to guides](../../guides/powershell/index.md) cover single tasks;
- [How it works](../../concepts/index.md) explains the ideas behind the module;
- [Advanced PowerShell](../../advanced/powershell/index.md) covers pipelines, errors, several releases and the SDK
  underneath the module.
