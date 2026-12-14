// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Adt;

/// <summary>What updating ADT rows did, and to how many rows.</summary>
/// <param name="Outcome">What it did, or <see langword="null"/> for a word NetBrain's page does not list.</param>
/// <param name="Count">How many rows it updated or inserted.</param>
public sealed record NetBrainAdtRowUpdate(NetBrainAdtUpdateOutcome? Outcome, int Count);
