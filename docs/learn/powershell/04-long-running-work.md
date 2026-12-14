<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. If a copy of the MPL was not distributed with this
file, You can obtain one at https://mozilla.org/MPL/2.0/.
SPDX-FileCopyrightText: 2026 Community NetBrain contributors
SPDX-License-Identifier: MPL-2.0 -->
# 4. Long-running work

Some of NetBrain's work runs as a task that takes minutes: discovery, benchmarks, topology builds, path
calculations, tuning, installs. In this lesson you start such work and either come back for it or wait for it.

## Start, then come back

Without `-Wait`, a command returns as soon as NetBrain has accepted the work:

```powershell
Start-NBDiscoveryTask 'Nightly core'
Get-NBDiscoveryTaskStatus 'Nightly core'
Get-NBDiscoveryResult 'Nightly core'
```

## Start and wait

`-Wait` follows the task to its end and writes its results. `-PollInterval` sets how often it checks and `-Timeout`
how long it waits in all. Both take a duration such as `30s`, `30m`, `1h 30m` or `00:30:00`; a bare number is
seconds, so scripts written for the older `-PollIntervalSec` and `-TimeoutSec` names, which still bind, keep working:

```powershell
Start-NBDiscoveryTask 'Nightly core' -Wait -Timeout 1h
Start-NBBenchmarkTask 'Daily benchmark' -Wait
Start-NBTopologyBuild Layer2 -Wait
```

A wait that runs out is an error (`NetBrainTimeout`); the work goes on in NetBrain, and you can come back for it.

## Paths

```powershell
$task = Start-NBPathCalculation 10.1.1.10 10.2.2.20
Get-NBPathCalculation $task -Wait
Get-NBPathCalculation $task -Hop
```

`Start-NBPathCalculation` resolves the source's gateway for you; `Resolve-NBGateway` shows the candidates when
you want to choose one.

## Many devices at once

Commands that take devices from the pipeline send them in one task where NetBrain allows it:

```powershell
Get-NBSiteDevice 'My Network/Lab/Rack 1' | Start-NBDeviceTune -Wait
```

## Exercises

1. Run a discovery task without `-Wait`, check its state twice, then read what it found.
2. Run the same task with `-Wait -Timeout 5s` and read the error when the wait runs out.
3. Calculate a path between two lab addresses and list its hops.
4. Tune the devices of a lab site and find any that failed to log in.

## Check yourself

<details><summary>What happens to the work when a <code>-Wait</code> times out?</summary>

Nothing: it keeps running in NetBrain. Only the wait ended; the matching `Get-` command reads its state or results
later.
</details>

<details><summary>Why pipe devices into <code>Start-NBDeviceTune</code> rather than loop over them?</summary>

It sends every piped device in one task, so NetBrain tunes them together and you wait once.
</details>

Next: [5. Automate](05-automate.md).
