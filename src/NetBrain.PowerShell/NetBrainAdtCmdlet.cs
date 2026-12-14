// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Collections;
using System.Globalization;
using System.Management.Automation;
using Community.NetBrain.Adt;
using Community.NetBrain.Services;

namespace Community.NetBrain.PowerShell;

/// <summary>The base of the manual ADT commands: the R12 or later service they need, and rows and columns read from hashtables.</summary>
public abstract class NetBrainAdtCmdlet : NetBrainServerCmdlet
{
    private protected NetBrainAdtCmdlet()
    {
    }

    /// <summary>Answers the ADT calls, or writes that the server's release is older than R12.</summary>
    private protected NetBrainAdtClient? Adt(string what) => Require<NetBrainR12Service>(what)?.Adt;

    /// <summary>Reads a hashtable of column names and values as a row, unwrapping PowerShell's objects.</summary>
    private protected static Dictionary<string, object?> ReadRow(IDictionary table)
    {
        Dictionary<string, object?> row = new(StringComparer.Ordinal);
        foreach (DictionaryEntry entry in table)
            row[Text(entry.Key)] = Value(entry.Value);
        return row;
    }

    /// <summary>Reads a column: a name (shown under the same name, a String column) or a hashtable with ColumnName, DisplayName, DataType, Description and CandidateValue.</summary>
    private protected static NetBrainAdtTableColumn ReadColumn(object value)
    {
        object? plain = Unwrap(value);
        if (plain is not IDictionary table)
        {
            string name = Text(plain);
            return new() { ColumnName = name, DisplayName = name, DataType = "String" };
        }
        string columnName = Text(Entry(table, "ColumnName") ?? Entry(table, "Name") ?? throw new PSArgumentException("A column's hashtable needs a ColumnName."));
        object? candidates = Unwrap(Entry(table, "CandidateValue") ?? Entry(table, "CandidateValues"));
        return new()
        {
            ColumnName = columnName,
            DisplayName = Entry(table, "DisplayName") is { } display ? Text(display) : columnName,
            DataType = Entry(table, "DataType") is { } type ? Text(type) : "String",
            Description = Entry(table, "Description") is { } description ? Text(description) : null,
            CandidateValues = candidates switch
            {
                null => [],
                string one => [one],
                IEnumerable many => [.. many.Cast<object?>().Select(Text)],
                var other => [Text(other)],
            },
        };
    }

    private static object? Value(object? value) => Unwrap(value) switch
    {
        object[] items when items.All(i => Unwrap(i) is string) => items.Select(i => (string)Unwrap(i)!).ToArray(),
        var other => other,
    };

    private static object? Unwrap(object? value) => value is PSObject wrapped ? wrapped.BaseObject : value;

    private static object? Entry(IDictionary table, string key) =>
        table.Keys.Cast<object>().FirstOrDefault(k => string.Equals(Convert.ToString(Unwrap(k), CultureInfo.InvariantCulture), key, StringComparison.OrdinalIgnoreCase)) is { } found ? table[found] : null;

    private static string Text(object? value) =>
        Convert.ToString(Unwrap(value), CultureInfo.InvariantCulture) is { Length: > 0 } text ? text : throw new PSArgumentException("A column name or value is empty.");
}
