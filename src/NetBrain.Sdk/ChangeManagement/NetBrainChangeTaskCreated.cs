// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.ChangeManagement;

/// <summary>Represents a Change Management task just created: its runbook's id and URL.</summary>
/// <param name="RunbookId">The runbook's id, which names the task to the other calls.</param>
/// <param name="RunbookUrl">The runbook's URL in NetBrain.</param>
public sealed record NetBrainChangeTaskCreated(string RunbookId, Uri? RunbookUrl);
