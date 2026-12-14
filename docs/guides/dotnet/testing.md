<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. If a copy of the MPL was not distributed with this
file, You can obtain one at https://mozilla.org/MPL/2.0/.
SPDX-FileCopyrightText: 2026 Community NetBrain contributors
SPDX-License-Identifier: MPL-2.0 -->
# Test code that uses the SDK

Every client, service and area client has a protected constructor for a test double and virtual members, so a test
replaces exactly what the code under test uses, with no mocking library and no server.

## The code under test

[!code-csharp[](../../../samples/NetBrain.Samples/Testing.cs#code)]

## The doubles

[!code-csharp[](../../../samples/NetBrain.Samples/Testing.cs#doubles)]

## The test

[!code-csharp[](../../../samples/NetBrain.Samples/Testing.cs#test)]

## Waiting code

Code that waits for NetBrain tasks takes the builder's `TimeProvider` (`UseTimeProvider`); a test gives it
`FakeTimeProvider` from Microsoft.Extensions.TimeProvider.Testing and advances it, so an hour-long wait runs at once.

## Mocking libraries

The members are virtual, so mocking libraries that subclass (Moq, NSubstitute) work too; a double written by hand,
as above, keeps the test readable and fails at compile time when the SDK changes.
