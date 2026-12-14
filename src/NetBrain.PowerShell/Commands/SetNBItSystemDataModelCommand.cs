// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Collections;
using System.Globalization;
using System.Management.Automation;
using Community.NetBrain.TriggeredAutomation;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Creates an Integrated IT System data model, or merges it into the one of that name (TAF, R10.1 and later).</para>
/// <para type="description">-Category is a hashtable of category names, each with its fields: a field is a name (shown under the same name in NetBrain) or a hashtable with Name, Label and Mappings, a hashtable of numbered values and how NetBrain shows them, such as @{ incident = @('description', @{ Name = 'state'; Label = 'State'; Mappings = @{ 0 = 'New'; 1 = 'In Progress' } }) }.</para>
/// </summary>
[Cmdlet(VerbsCommon.Set, "NBItSystemDataModel", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(void))]
public sealed class SetNBItSystemDataModelCommand : NetBrainTafCmdlet
{
    /// <summary><para type="description">The definition's name.</para></summary>
    [Parameter(Mandatory = true, Position = 0)]
    public string Name { get; set; } = string.Empty;

    /// <summary><para type="description">The source address, which triggers name as their -Source.</para></summary>
    [Parameter(Mandatory = true, Position = 1)]
    public string Source { get; set; } = string.Empty;

    /// <summary><para type="description">The definition's description.</para></summary>
    [Parameter]
    public string? Description { get; set; }

    /// <summary><para type="description">The categories and their fields, as a hashtable.</para></summary>
    [Parameter(Mandatory = true)]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Usage", "CA2227:Collection properties should be read only", Justification = "A cmdlet parameter is set by PowerShell.")]
    public IDictionary Category { get; set; } = null!;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        NetBrainItSystemModel model;
        try
        {
            model = new() { Name = Name, Source = Source, Description = Description, Categories = [.. Category.Cast<DictionaryEntry>().Select(Read)] };
        }
        catch (PSArgumentException e)
        {
            WriteError(new ErrorRecord(e, "BadCategory", ErrorCategory.InvalidArgument, Category));
            return;
        }
        if (Taf("Set-NBItSystemDataModel") is not { } taf || !ShouldProcess(Name, "Set the IT System data model")) return;
        _ = TryRun(ct => taf.SetDataModelAsync(model, ct), Name);
    }

    private static NetBrainItSystemCategory Read(DictionaryEntry category)
    {
        object? fields = category.Value is PSObject p ? p.BaseObject : category.Value;
        IEnumerable<object?> list = fields is IEnumerable many and not string and not IDictionary ? many.Cast<object?>() : [fields];
        return new() { Name = Text(category.Key), Fields = [.. list.Select(Field)] };
    }

    private static NetBrainItSystemField Field(object? value)
    {
        value = value is PSObject p ? p.BaseObject : value;
        if (value is not IDictionary table)
        {
            string name = Text(value);
            return new() { Name = name, Label = name };
        }
        string fieldName = Text(Entry(table, "Name") ?? throw new PSArgumentException("A field's hashtable needs a Name."));
        IDictionary? mappings = (Entry(table, "Mappings") is PSObject m ? m.BaseObject : Entry(table, "Mappings")) as IDictionary;
        return new()
        {
            Name = fieldName,
            Label = Entry(table, "Label") is { } label ? Text(label) : fieldName,
            Mappings = mappings is null ? [] : [.. mappings.Cast<DictionaryEntry>().Select(e => new NetBrainItSystemValueMapping
            {
                Value = int.TryParse(Text(e.Key), NumberStyles.Integer, CultureInfo.InvariantCulture, out int n) ? n : throw new PSArgumentException("A mapping's value must be a whole number, not '" + Text(e.Key) + "'."),
                Label = Text(e.Value),
            })],
        };
    }

    private static object? Entry(IDictionary table, string key) =>
        table.Keys.Cast<object>().FirstOrDefault(k => string.Equals(Text(k), key, StringComparison.OrdinalIgnoreCase)) is { } found ? table[found] : null;

    private static string Text(object? value) =>
        Convert.ToString(value is PSObject p ? p.BaseObject : value, CultureInfo.InvariantCulture) is { Length: > 0 } text ? text : throw new PSArgumentException("A category, field or label is empty.");
}
