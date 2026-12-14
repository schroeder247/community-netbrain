// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;

namespace Community.NetBrain.TriggeredAutomation;

/// <summary>
/// An event from a third-party system for TAF (Triggered Automation Framework) to act on: its raw data and how to match
/// it. Each call sends only the fields it takes.
/// </summary>
public sealed record NetBrainTafRequest
{
    /// <summary>Gets the event's raw data, a JSON object, as the third-party system has it.</summary>
    public required JsonElement SpecificData { get; init; }

    /// <summary>Gets where the call works; NetBrain's only domain when <see langword="null"/>.</summary>
    public NetBrainTafDomain? Domain { get; init; }

    /// <summary>Gets the source address of an IT System Mapping in System Management.</summary>
    public string? Source { get; init; }

    /// <summary>Gets the category of that IT System Mapping.</summary>
    public string? Category { get; init; }

    /// <summary>Gets an existing NetBrain incident to add to (<c>nbIncidentId</c>).</summary>
    public string? IncidentId { get; init; }

    /// <summary>Gets the task id an earlier trigger answered, whose incident type to use again.</summary>
    public string? TaskId { get; init; }

    /// <summary>Gets the third-party ticket's id, recorded with the raw data.</summary>
    public string? TicketId { get; init; }

    /// <summary>Gets the access code a new incident gets (R11.1b and later); NetBrain makes one up when <see langword="null"/>.</summary>
    public string? AccessCode { get; init; }
}
