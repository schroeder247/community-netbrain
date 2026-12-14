<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0 -->
# 4. Long-running work

Discovery, benchmarks, topology builds, path calculations and installs run as NetBrain tasks. In this lesson you
start one and wait for the run you started.

> [!NOTE]
> Scripting in PowerShell instead? The same lesson for the module is [4. Long-running work](../powershell/04-long-running-work.md).
> The ideas behind this lesson: [Sessions and sign-in](../../concepts/sessions.md).

## Run and wait

[!code-csharp[](../../../samples/NetBrain.Samples/LongRunningWork.cs#discovery)]

`RunAndWaitAsync` starts the task and follows *this* run, not one that was already going. Every long-running call
takes a `NetBrainPollingOptions` in the same place: `Interval` is how often it asks and `Timeout` how long it waits in
all, and each left unset keeps the area's default. A timeout throws `TimeoutException`; the task keeps running in
NetBrain. A cancelled token stops the wait, not the task.

## Paths

[!code-csharp[](../../../samples/NetBrain.Samples/LongRunningWork.cs#path)]

## Start now, wait later

[!code-csharp[](../../../samples/NetBrain.Samples/LongRunningWork.cs#resume)]

Every area whose work has an id has the parts separately: a start call that answers the id, `GetStatusAsync`, and
`WaitAsync(id, polling)`, which takes up the wait from any process that has the id.

## Time

The SDK reads time and waits only through the `TimeProvider` you give the builder (`UseTimeProvider`), so a test
with a fake time provider can run a two-hour wait in no time.

## Exercises

1. Run a discovery task with a one-minute timeout and handle the timeout.
2. Start a path calculation, store its task id, and wait for it in a second method.
3. Cancel a wait with a `CancellationTokenSource` after five seconds.

## Check yourself

<details><summary>What happens to the NetBrain task when <code>RunAndWaitAsync</code> times out?</summary>

Nothing: it keeps running. Only the wait ended, and the task id lets you come back for it.
</details>

<details><summary>How do you test code that waits for hours?</summary>

Give the builder a fake `TimeProvider` and advance it from the test: every wait in the SDK uses it.
</details>

Next: [5. In an application](05-in-an-application.md).
