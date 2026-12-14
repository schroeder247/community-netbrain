// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Buffers;
using System.Globalization;
using System.Text.Json;
using Community.NetBrain.Http;
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.Adt;

/// <summary>
/// Manages manual ADTs (Automation Data Tables, R12.1 and later): tables filled by hand, with static columns such as
/// String or Int, created, read, locked and deleted, and their columns and rows changed. A table's rows are dictionaries of
/// column names and values: text, numbers, Booleans, times, lists of text or <see cref="JsonElement"/>.
/// </summary>
public class NetBrainAdtClient
{
    private const string Tables = "/V3/CMDB/ADT/Manual/Tables";

    private readonly NetBrainTransport? _transport;

    /// <summary>Initializes a client for a mock, which overrides the members it uses.</summary>
    protected NetBrainAdtClient()
    {
    }

    internal NetBrainAdtClient(NetBrainTransport transport) => _transport = transport;

    private protected NetBrainTransport Transport =>
        _transport ?? throw new InvalidOperationException("This client was made for a mock; override the members the test uses.");

    /// <summary>Gets a handle on the manual ADT <paramref name="id"/>; no call is made until one of its methods is.</summary>
    /// <param name="id">The table's id.</param>
    /// <returns>The handle.</returns>
    public virtual NetBrainAdtTableClient this[string id]
    {
        get
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(id);
            return new NetBrainAdtTableClient(this, id);
        }
    }

    /// <summary>Answers a manual ADT by its id (<c>GET /V3/CMDB/ADT/Manual/Tables/{id}</c>).</summary>
    /// <param name="id">The table's id.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The table, with its columns and rows.</returns>
    /// <exception cref="NetBrainNotFoundException">NetBrain answered no table with this id.</exception>
    /// <exception cref="NetBrainApiException">NetBrain says it has no such table (<see cref="NetBrainApiErrorKind.NotFound"/>), or refused.</exception>
    /// <remarks>The id goes in the path, as the cURL examples put it (the Python examples send it as a query parameter; docs/upstream-defects.md, NB-API-080).</remarks>
    public virtual Task<NetBrainAdtTable> GetTableAsync(string id, CancellationToken cancellationToken = default) =>
        TableAsync(NetBrainRequest.Get(Tables + "/{id}").Route("id", Required(id)), "id '" + id + "'", cancellationToken);

    /// <summary>Answers a manual ADT by its id, or <see langword="null"/> when NetBrain has none with it.</summary>
    /// <param name="id">The table's id.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The table, or <see langword="null"/>.</returns>
    public virtual Task<NetBrainAdtTable?> FindTableAsync(string id, CancellationToken cancellationToken = default) =>
        NetBrainFind.OrNullAsync(GetTableAsync(id, cancellationToken));

    /// <summary>Answers a manual ADT by its path, such as <c>Shared Tables/ADT Test1</c> (<c>GET /V3/CMDB/ADT/Manual/Tables?path=</c>).</summary>
    /// <param name="path">The table's path.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The table, with its columns and rows.</returns>
    /// <exception cref="NetBrainNotFoundException">NetBrain answered no table at this path.</exception>
    /// <exception cref="NetBrainApiException">NetBrain says it has no such table (<see cref="NetBrainApiErrorKind.NotFound"/>), or refused.</exception>
    public virtual Task<NetBrainAdtTable> GetTableByPathAsync(string path, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        return TableAsync(NetBrainRequest.Get(Tables).Query("path", path), "path '" + path + "'", cancellationToken);
    }

    /// <summary>Answers a manual ADT by its path, or <see langword="null"/> when NetBrain has none there.</summary>
    /// <param name="path">The table's path.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The table, or <see langword="null"/>.</returns>
    public virtual Task<NetBrainAdtTable?> FindTableByPathAsync(string path, CancellationToken cancellationToken = default) =>
        NetBrainFind.OrNullAsync(GetTableByPathAsync(path, cancellationToken));

    /// <summary>Creates a manual ADT (<c>POST /V3/CMDB/ADT/Manual/Tables</c>).</summary>
    /// <param name="table">The name, folder and columns.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The new table, with its id.</returns>
    public virtual Task<NetBrainAdtTable> CreateTableAsync(NetBrainAdtTableDefinition table, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(table);
        ArgumentException.ThrowIfNullOrWhiteSpace(table.Name, nameof(table));
        ArgumentException.ThrowIfNullOrWhiteSpace(table.Location, nameof(table));
        if (table.Columns.Count == 0) throw new ArgumentException("A manual ADT needs at least one column.", nameof(table));
        RequireColumns(table.Columns, nameof(table));
        return Transport.SendAsync(NetBrainRequest.Post(Tables).Body(new AdtNewTableRequest(table.Name, table.Location, table.Description, table.Columns), AdtJsonContext.Default.AdtNewTableRequest),
            AdtJsonContext.Default.AdtTableEnvelope, static reply => reply.TableInfo ?? new NetBrainAdtTable(), cancellationToken);
    }

    /// <summary>Deletes a manual ADT by its id (<c>DELETE /V3/CMDB/ADT/Manual/Tables/{id}</c>).</summary>
    /// <param name="id">The table's id.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes when the table is deleted.</returns>
    public virtual Task DeleteTableAsync(string id, CancellationToken cancellationToken = default) =>
        Transport.SendAsync(NetBrainRequest.Delete(Tables + "/{id}").Route("id", Required(id)), cancellationToken);

    /// <summary>Deletes a manual ADT by its path (<c>DELETE /V3/CMDB/ADT/Manual/Tables?path=</c>).</summary>
    /// <param name="path">The table's path.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes when the table is deleted.</returns>
    public virtual Task DeleteTableByPathAsync(string path, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        return Transport.SendAsync(NetBrainRequest.Delete(Tables).Query("path", path), cancellationToken);
    }

    /// <summary>Adds columns to a manual ADT (<c>POST /V3/CMDB/ADT/Manual/Tables/{id}/Columns</c>).</summary>
    /// <param name="id">The table's id.</param>
    /// <param name="columns">The columns.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>How many columns NetBrain added.</returns>
    public virtual Task<int> AddColumnsAsync(string id, IEnumerable<NetBrainAdtTableColumn> columns, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(columns);
        List<NetBrainAdtTableColumn> list = [.. columns];
        if (list.Count == 0) throw new ArgumentException("Name at least one column.", nameof(columns));
        RequireColumns(list, nameof(columns));
        return CountAsync(NetBrainRequest.Post(Tables + "/{id}/Columns").Route("id", Required(id)).Body(new AdtColumnsRequest(list), AdtJsonContext.Default.AdtColumnsRequest), cancellationToken);
    }

    /// <summary>Deletes a column of a manual ADT (<c>DELETE /V3/CMDB/ADT/Manual/Tables/{id}/Columns/{ColumnName}</c>).</summary>
    /// <param name="id">The table's id.</param>
    /// <param name="columnName">The column's name.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes when the column is deleted.</returns>
    public virtual Task DeleteColumnAsync(string id, string columnName, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(columnName);
        return Transport.SendAsync(NetBrainRequest.Delete(Tables + "/{id}/Columns/{columnName}").Route("id", Required(id)).Route("columnName", columnName), cancellationToken);
    }

    /// <summary>Adds rows to a manual ADT (<c>POST /V3/CMDB/ADT/Manual/Tables/{id}/Rows</c>).</summary>
    /// <param name="id">The table's id.</param>
    /// <param name="rows">The rows, each a dictionary of column names and values.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>How many rows NetBrain added.</returns>
    public virtual Task<int> AddRowsAsync(string id, IEnumerable<IReadOnlyDictionary<string, object?>> rows, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(rows);
        List<IReadOnlyDictionary<string, object?>> list = [.. rows];
        if (list.Count == 0) throw new ArgumentException("Give at least one row.", nameof(rows));
        string body = Json(writer =>
        {
            writer.WriteStartObject();
            writer.WriteStartArray("rowDatas");
            foreach (IReadOnlyDictionary<string, object?> row in list) WriteRow(writer, row);
            writer.WriteEndArray();
            writer.WriteEndObject();
        });
        return CountAsync(NetBrainRequest.Post(Tables + "/{id}/Rows").Route("id", Required(id)).Json(body), cancellationToken);
    }

    /// <summary>Updates the rows of a manual ADT that match a condition (<c>PUT /V3/CMDB/ADT/Manual/Tables/{id}/Rows</c>).</summary>
    /// <param name="id">The table's id.</param>
    /// <param name="condition">The column values a row must have.</param>
    /// <param name="values">The column values to set.</param>
    /// <param name="insertIfNotMatched">Whether to insert a row when none matches.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>What NetBrain did, and to how many rows.</returns>
    public virtual async Task<NetBrainAdtRowUpdate> UpdateRowsAsync(string id, IReadOnlyDictionary<string, object?> condition, IReadOnlyDictionary<string, object?> values,
        bool insertIfNotMatched = false, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(condition);
        ArgumentNullException.ThrowIfNull(values);
        if (condition.Count == 0) throw new ArgumentException("Name at least one column value to match.", nameof(condition));
        if (values.Count == 0) throw new ArgumentException("Give at least one column value to set.", nameof(values));
        string body = Json(writer =>
        {
            writer.WriteStartObject();
            writer.WritePropertyName("condition");
            WriteRow(writer, condition);
            writer.WritePropertyName("updateData");
            WriteRow(writer, values);
            writer.WriteBoolean("insertifnotMatch", insertIfNotMatched);
            writer.WriteEndObject();
        });
        AdtCountEnvelope reply = await Transport.SendAsync(NetBrainRequest.Put(Tables + "/{id}/Rows").Route("id", Required(id)).Json(body), AdtJsonContext.Default.AdtCountEnvelope,
            static r => r, cancellationToken).ConfigureAwait(false);
        NetBrainAdtUpdateOutcome? outcome = reply.Result switch
        {
            "Update" => NetBrainAdtUpdateOutcome.Updated,
            "NotMatched" => NetBrainAdtUpdateOutcome.NotMatched,
            "Insert" => NetBrainAdtUpdateOutcome.Inserted,
            _ => null,
        };
        return new NetBrainAdtRowUpdate { Outcome = outcome, Count = reply.Count ?? 0 };
    }

    /// <summary>Deletes the rows of a manual ADT that match a condition (<c>DELETE /V3/CMDB/ADT/Manual/Tables/{id}/Rows</c>).</summary>
    /// <param name="id">The table's id.</param>
    /// <param name="condition">The column values a row must have.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>How many rows NetBrain deleted.</returns>
    /// <remarks>The condition goes in the body, as the examples send it; the page says the call takes no body (docs/upstream-defects.md, NB-API-080).</remarks>
    public virtual Task<int> DeleteRowsAsync(string id, IReadOnlyDictionary<string, object?> condition, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(condition);
        if (condition.Count == 0) throw new ArgumentException("Name at least one column value to match; deleting every row this way is refused.", nameof(condition));
        string body = Json(writer =>
        {
            writer.WriteStartObject();
            writer.WritePropertyName("condition");
            WriteRow(writer, condition);
            writer.WriteEndObject();
        });
        return CountAsync(NetBrainRequest.Delete(Tables + "/{id}/Rows").Route("id", Required(id)).Json(body), cancellationToken);
    }

    /// <summary>Locks a manual ADT, with a password or without, or changes its lock (<c>PUT /V3/CMDB/ADT/Manual/Tables/{id}/LockSettings</c>).</summary>
    /// <param name="id">The table's id.</param>
    /// <param name="lockSettings">The password, if any, and note.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes when the table is locked.</returns>
    public virtual Task LockAsync(string id, NetBrainAdtLock lockSettings, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(lockSettings);
        AdtLockRequest body = new(true, new AdtLockSettings(lockSettings.Password is null ? 0 : 1, lockSettings.Password, lockSettings.Annotation));
        return Transport.SendAsync(NetBrainRequest.Put(Tables + "/{id}/LockSettings").Route("id", Required(id)).Body(body, AdtJsonContext.Default.AdtLockRequest), cancellationToken);
    }

    /// <summary>Unlocks a manual ADT (<c>PUT /V3/CMDB/ADT/Manual/Tables/{id}/unLock</c>).</summary>
    /// <param name="id">The table's id.</param>
    /// <param name="password">The lock's password; not needed when the table was locked without one, the user owns it or is a domain admin.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes when the table is unlocked.</returns>
    public virtual Task UnlockAsync(string id, string? password = null, CancellationToken cancellationToken = default) =>
        Transport.SendAsync(NetBrainRequest.Put(Tables + "/{id}/unLock").Route("id", Required(id)).Body(new AdtUnlockRequest(password), AdtJsonContext.Default.AdtUnlockRequest), cancellationToken);

    private Task<NetBrainAdtTable> TableAsync(NetBrainRequest request, string key, CancellationToken cancellationToken) =>
        Transport.SendAsync(request, AdtJsonContext.Default.AdtTableEnvelope,
            reply => reply.TableInfo ?? throw new NetBrainNotFoundException("NetBrain answered no manual ADT with " + key + "."), cancellationToken);

    private static void RequireColumns(IReadOnlyList<NetBrainAdtTableColumn> columns, string parameter)
    {
        if (columns.Any(static c => c is null || string.IsNullOrWhiteSpace(c.ColumnName) || string.IsNullOrWhiteSpace(c.DisplayName) || string.IsNullOrWhiteSpace(c.DataType)))
            throw new ArgumentException("Every column needs its column name, display name and data type.", parameter);
    }

    private Task<int> CountAsync(NetBrainRequest request, CancellationToken cancellationToken) =>
        Transport.SendAsync(request, AdtJsonContext.Default.AdtCountEnvelope, static reply => reply.Count ?? 0, cancellationToken);

    private static string Required(string id)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        return id;
    }

    private static string Json(Action<Utf8JsonWriter> write)
    {
        ArrayBufferWriter<byte> buffer = new();
        using (Utf8JsonWriter writer = new(buffer))
        {
            write(writer);
        }
        return System.Text.Encoding.UTF8.GetString(buffer.WrittenSpan);
    }

    private static void WriteRow(Utf8JsonWriter writer, IReadOnlyDictionary<string, object?> row)
    {
        writer.WriteStartObject();
        foreach (KeyValuePair<string, object?> cell in row)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(cell.Key, nameof(row));
            writer.WritePropertyName(cell.Key);
            WriteValue(writer, cell.Value);
        }
        writer.WriteEndObject();
    }

    private static void WriteValue(Utf8JsonWriter writer, object? value)
    {
        switch (value)
        {
            case null: writer.WriteNullValue(); break;
            case string text: writer.WriteStringValue(text); break;
            case bool flag: writer.WriteBooleanValue(flag); break;
            case int or long or short or byte or sbyte or ushort or uint or ulong: writer.WriteRawValue(Convert.ToString(value, CultureInfo.InvariantCulture)!); break;
            case double d: writer.WriteNumberValue(d); break;
            case float f: writer.WriteNumberValue(f); break;
            case decimal m: writer.WriteNumberValue(m); break;
            case DateTimeOffset time: writer.WriteStringValue(NetBrainValues.MomentText(time)); break;
            case DateTime time: writer.WriteStringValue((time.Kind == DateTimeKind.Unspecified ? DateTime.SpecifyKind(time, DateTimeKind.Local) : time).ToUniversalTime().ToString("yyyy-MM-dd'T'HH:mm:ss.fff'Z'", CultureInfo.InvariantCulture)); break;
            case JsonElement element: element.WriteTo(writer); break;
            case IEnumerable<string> list:
                writer.WriteStartArray();
                foreach (string item in list) writer.WriteStringValue(item);
                writer.WriteEndArray();
                break;
            default: writer.WriteStringValue(Convert.ToString(value, CultureInfo.InvariantCulture)); break;
        }
    }
}
