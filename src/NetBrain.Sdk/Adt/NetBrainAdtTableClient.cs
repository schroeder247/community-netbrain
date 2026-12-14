// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Adt;

/// <summary>
/// One manual ADT, named by its id: what <see cref="NetBrainAdtClient"/>'s indexer answers, without a call (ADR 0009 §6).
/// Each method is the ADT client's method for this table.
/// </summary>
/// <example>
/// <code>
/// NetBrainAdtTableClient inventory = netbrain.Adt[created.Id!];
/// await inventory.AddRowsAsync([new Dictionary&lt;string, object?&gt; { ["hostname"] = "core1" }]);
/// NetBrainAdtTable? table = await inventory.FindAsync();
/// </code>
/// </example>
public class NetBrainAdtTableClient
{
    private readonly NetBrainAdtClient? _adt;

    /// <summary>Initializes a handle for a mock, which overrides the members it uses.</summary>
    protected NetBrainAdtTableClient()
    {
        Id = string.Empty;
    }

    internal NetBrainAdtTableClient(NetBrainAdtClient adt, string id)
    {
        _adt = adt;
        Id = id;
    }

    /// <summary>Gets the table's id.</summary>
    public virtual string Id { get; }

    private NetBrainAdtClient Adt =>
        _adt ?? throw new InvalidOperationException("This handle was made for a mock; override the members the test uses.");

    /// <summary>Answers the table, with its columns and rows.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The table.</returns>
    /// <exception cref="NetBrainNotFoundException">NetBrain answered no table with this id.</exception>
    /// <exception cref="NetBrainApiException">NetBrain says it has no such table (<see cref="NetBrainApiErrorKind.NotFound"/>), or refused.</exception>
    public virtual Task<NetBrainAdtTable> GetAsync(CancellationToken cancellationToken = default) => Adt.GetTableAsync(Id, cancellationToken);

    /// <summary>Answers the table, or <see langword="null"/> when NetBrain has none with this id.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The table, or <see langword="null"/>.</returns>
    public virtual Task<NetBrainAdtTable?> FindAsync(CancellationToken cancellationToken = default) => Adt.FindTableAsync(Id, cancellationToken);

    /// <summary>Deletes the table.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes when the table is deleted.</returns>
    public virtual Task DeleteAsync(CancellationToken cancellationToken = default) => Adt.DeleteTableAsync(Id, cancellationToken);

    /// <summary>Adds columns to the table.</summary>
    /// <param name="columns">The columns.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>How many columns NetBrain added.</returns>
    public virtual Task<int> AddColumnsAsync(IEnumerable<NetBrainAdtTableColumn> columns, CancellationToken cancellationToken = default) =>
        Adt.AddColumnsAsync(Id, columns, cancellationToken);

    /// <summary>Deletes a column of the table.</summary>
    /// <param name="columnName">The column's name.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes when the column is deleted.</returns>
    public virtual Task DeleteColumnAsync(string columnName, CancellationToken cancellationToken = default) => Adt.DeleteColumnAsync(Id, columnName, cancellationToken);

    /// <summary>Adds rows to the table.</summary>
    /// <param name="rows">The rows, each a dictionary of column names and values.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>How many rows NetBrain added.</returns>
    public virtual Task<int> AddRowsAsync(IEnumerable<IReadOnlyDictionary<string, object?>> rows, CancellationToken cancellationToken = default) =>
        Adt.AddRowsAsync(Id, rows, cancellationToken);

    /// <summary>Updates the rows of the table that match a condition.</summary>
    /// <param name="condition">The column values a row must have.</param>
    /// <param name="values">The column values to set.</param>
    /// <param name="insertIfNotMatched">Whether to insert a row when none matches.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>What NetBrain did, and to how many rows.</returns>
    public virtual Task<NetBrainAdtRowUpdate> UpdateRowsAsync(IReadOnlyDictionary<string, object?> condition, IReadOnlyDictionary<string, object?> values, bool insertIfNotMatched = false,
        CancellationToken cancellationToken = default) =>
        Adt.UpdateRowsAsync(Id, condition, values, insertIfNotMatched, cancellationToken);

    /// <summary>Deletes the rows of the table that match a condition.</summary>
    /// <param name="condition">The column values a row must have.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>How many rows NetBrain deleted.</returns>
    public virtual Task<int> DeleteRowsAsync(IReadOnlyDictionary<string, object?> condition, CancellationToken cancellationToken = default) =>
        Adt.DeleteRowsAsync(Id, condition, cancellationToken);

    /// <summary>Locks the table, with a password or without, or changes its lock.</summary>
    /// <param name="lockSettings">The password, if any, and note.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes when the table is locked.</returns>
    public virtual Task LockAsync(NetBrainAdtLock lockSettings, CancellationToken cancellationToken = default) => Adt.LockAsync(Id, lockSettings, cancellationToken);

    /// <summary>Unlocks the table.</summary>
    /// <param name="password">The lock's password; not needed when the table was locked without one, the user owns it or is a domain admin.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes when the table is unlocked.</returns>
    public virtual Task UnlockAsync(string? password = null, CancellationToken cancellationToken = default) => Adt.UnlockAsync(Id, password, cancellationToken);

    /// <summary>Answers the table's id.</summary>
    /// <returns>The id.</returns>
    public override string ToString() => Id;
}
