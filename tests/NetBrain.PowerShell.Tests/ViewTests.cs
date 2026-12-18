// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Xml.Linq;
using Xunit;
using SmaPowerShell = System.Management.Automation.PowerShell;

namespace Community.NetBrain.PowerShell.Tests;

/// <summary>The default views: one for every type a command writes, naming real properties, and never an id, a secret or a raw payload.</summary>
public sealed class ViewTests
{
    private static readonly string s_folder = Path.GetDirectoryName(typeof(NetBrainCmdlet).Assembly.Location)!;

    /// <summary>Ids that people read and type (incident numbers, AWS account numbers, front server names, VLANs), not GUIDs.</summary>
    private static readonly HashSet<string> s_readableIds = new(StringComparer.Ordinal)
    {
        "NetBrainIncident.Id",
        "NetBrainFrontServer.Id",
        "NetBrainAwsAccount.AccountId",
        "NetBrainTafIncident.IncidentId",
        "NetBrainPortalTicket.PortalId",
        "NetBrainOneIpEntry.VlanId",
        "NetBrainAwsAccount.FrontServerAndGroupId",
        "NetBrainAzureAccount.FrontServerAndGroupId",
    };

    private static readonly string[] s_secretWords = ["Password", "Secret", "Community", "Token", "Ticket", "PassKey"];

    private static IReadOnlyList<(string Type, string? Property, string? Script)> Columns()
    {
        XDocument document = XDocument.Load(Path.Combine(s_folder, "Community.NetBrain.format.ps1xml"));
        return [.. document.Descendants("View").SelectMany(view =>
        {
            string type = view.Element("ViewSelectedBy")!.Element("TypeName")!.Value;
            return view.Descendants().Where(e => e.Name.LocalName is "TableColumnItem" or "ListItem")
                .Select(item => (type, item.Element("PropertyName")?.Value, item.Element("ScriptBlock")?.Value));
        })];
    }

    private static IEnumerable<Type> OutputTypes() =>
        typeof(Commands.InvokeNBApiCommand).Assembly.GetTypes()
            .Where(t => typeof(Cmdlet).IsAssignableFrom(t) && !t.IsAbstract)
            .SelectMany(t => t.GetCustomAttributes<OutputTypeAttribute>())
            .SelectMany(o => o.Type)
            .Select(t => t.Type)
            .OfType<Type>()
            .Where(t => !t.IsPrimitive && !t.IsEnum && t != typeof(string) && t != typeof(void) && t != typeof(object) && t != typeof(PSObject) && t != typeof(FileInfo) && t != typeof(Uri))
            .Distinct();

    private static Type Resolve(string name) =>
        typeof(NetBrainClient).Assembly.GetType(name) ?? typeof(NetBrainCmdlet).Assembly.GetType(name) ?? throw new InvalidOperationException("A view selects " + name + ", which is no type.");

    [Fact]
    public void Every_type_a_command_writes_has_a_view()
    {
        HashSet<string> viewed = [.. Columns().Select(c => c.Type)];

        Assert.Empty(OutputTypes().Where(t => !viewed.Contains(t.FullName!) && !(t.BaseType is { } b && viewed.Contains(b.FullName!))).Select(t => t.FullName));
    }

    [Fact]
    public void Every_column_names_a_property_of_its_type_and_every_script_block_parses()
    {
        foreach ((string type, string? property, string? script) in Columns())
        {
            if (property is not null)
                Assert.True(Resolve(type).GetProperty(property, BindingFlags.Public | BindingFlags.Instance) is not null, type + " has no property " + property + ".");
            else
                _ = ScriptBlock.Create(Assert.IsType<string>(script));
        }
    }

    [Fact]
    public void No_view_shows_a_GUID_id_or_a_secret()
    {
        foreach ((string type, string? property, string? script) in Columns())
        {
            string shortType = type[(type.LastIndexOf('.') + 1)..];
            if (property is not null)
            {
                Assert.False(property.EndsWith("Id", StringComparison.Ordinal) && !s_readableIds.Contains(shortType + "." + property), shortType + " shows the id " + property + ".");
                Assert.DoesNotContain(s_secretWords, w => property.Contains(w, StringComparison.OrdinalIgnoreCase));
            }
            else
            {
                // A script may say whether a download ticket is there, never show it.
                string text = script!.Replace("[bool]$_.DownloadTicketId", string.Empty, StringComparison.Ordinal);
                Assert.DoesNotContain(s_secretWords, w => text.Contains(w, StringComparison.OrdinalIgnoreCase));
            }
        }
    }

    [Fact]
    public void Every_view_formats_an_empty_record_without_an_error()
    {
        using SmaPowerShell shell = ModuleHarness.Shell();
        shell.AddCommand("Import-Module").AddParameter("Name", Path.Combine(s_folder, "Community.NetBrain.psd1")).Invoke();
        // A view of an abstract type (the discovery watch's updates) formats each concrete type that derives from it.
        foreach (Type type in Columns().Select(c => Resolve(c.Type)).Distinct()
            .SelectMany(t => t.IsAbstract ? t.Assembly.GetTypes().Where(d => !d.IsAbstract && t.IsAssignableFrom(d)) : [t]))
        {
            // An object no constructor ran on: every list null, the hardest case for the script blocks.
            object record = RuntimeHelpers.GetUninitializedObject(type);
            shell.Commands.Clear();
            shell.AddCommand("Format-Table").AddParameter("InputObject", record).AddParameter("DisplayError").AddCommand("Out-String");
            string table = string.Concat(shell.Invoke().Select(o => o.ToString()));
            shell.Commands.Clear();
            shell.AddCommand("Format-List").AddParameter("InputObject", record).AddParameter("DisplayError").AddCommand("Out-String");
            string list = string.Concat(shell.Invoke().Select(o => o.ToString()));

            Assert.False(shell.HadErrors, type.FullName + ": " + string.Join("; ", shell.Streams.Error));
            Assert.DoesNotContain("#ERR", table + list, StringComparison.Ordinal);
        }
    }
}
