// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Collections;
using System.Management.Automation;
using System.Security;
using Community.NetBrain.Adt;
using Xunit;
using static Community.NetBrain.PowerShell.Tests.ModuleHarness;
using SmaPowerShell = System.Management.Automation.PowerShell;

namespace Community.NetBrain.PowerShell.Tests;

public sealed class AdtCommandTests
{
    private const string Tables = "/V3/CMDB/ADT/Manual/Tables";

    [Fact]
    public async Task A_table_is_created_from_names_and_hashtables_and_its_rows_read_as_objects()
    {
        using ModuleServer server = new();
        server.Answer("POST", Tables, "\"tableInfo\":{\"id\":\"t-1\",\"name\":\"Inventory\",\"columns\":[]}");
        server.Answer("GET", Tables + "/t-1", "\"tableInfo\":{\"id\":\"t-1\",\"rows\":[{\"host\":\"R1\",\"rack\":3}]}");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R13);
        NetBrainConnection connection = await ConnectAsync(client);
        using SmaPowerShell create = Command("New-NBAdtTable", connection);
        create.AddParameter("Name", "Inventory").AddParameter("Location", "/Shared Tables").AddParameter("Confirm", false)
            .AddParameter("Column", new object[] { "host", new Hashtable { ["ColumnName"] = "rack", ["DataType"] = "Int", ["CandidateValue"] = new object[] { "1", "2" } } });
        using SmaPowerShell rows = Command("Get-NBAdtRow", connection);

        PSObject[] table = await InvokeAsync(create);
        PSObject[] read = await InvokeAsync(rows, [.. table.Select(t => t.BaseObject)]);

        Assert.False(create.HadErrors, string.Join("; ", create.Streams.Error));
        Assert.Equal("{\"name\":\"Inventory\",\"location\":\"/Shared Tables\",\"columns\":[{\"columnName\":\"host\",\"displayName\":\"host\",\"dataType\":\"String\",\"candidateValue\":[]},"
            + "{\"columnName\":\"rack\",\"displayName\":\"rack\",\"dataType\":\"Int\",\"candidateValue\":[\"1\",\"2\"]}]}", server.Body("POST", Tables));
        PSObject row = Assert.Single(read);
        Assert.Equal(("R1", 3L), ((string)row.Properties["host"].Value, (long)row.Properties["rack"].Value));
    }

    [Fact]
    public async Task Piped_hashtable_rows_go_in_one_call_and_matching_rows_are_updated_and_deleted()
    {
        using ModuleServer server = new();
        server.Answer("POST", Tables + "/t-1/Rows", "\"count\":2");
        server.Answer("PUT", Tables + "/t-1/Rows", "\"result\":\"Update\",\"count\":1");
        server.Answer("DELETE", Tables + "/t-1/Rows", "\"count\":1");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R12);
        NetBrainConnection connection = await ConnectAsync(client);
        using SmaPowerShell add = Command("Add-NBAdtRow", connection);
        add.AddParameter("Id", "t-1").AddParameter("Confirm", false);
        using SmaPowerShell set = Command("Set-NBAdtRow", connection);
        set.AddParameter("Id", "t-1").AddParameter("Condition", new Hashtable { ["host"] = "R1" }).AddParameter("Value", new Hashtable { ["rack"] = 4 }).AddParameter("Confirm", false);
        using SmaPowerShell remove = Command("Remove-NBAdtRow", connection);
        remove.AddParameter("Id", "t-1").AddParameter("Condition", new Hashtable { ["host"] = "R2" }).AddParameter("Confirm", false);

        PSObject[] added = await InvokeAsync(add, new Hashtable { ["host"] = "R1" }, new Hashtable { ["host"] = "R2" });
        PSObject[] updated = await InvokeAsync(set);
        PSObject[] deleted = await InvokeAsync(remove);

        Assert.Equal(2, Assert.Single(added).BaseObject);
        Assert.Equal("{\"rowDatas\":[{\"host\":\"R1\"},{\"host\":\"R2\"}]}", server.Body("POST", Tables + "/t-1/Rows"));
        Assert.Equal(new NetBrainAdtRowUpdate { Outcome = NetBrainAdtUpdateOutcome.Updated, Count = 1 }, Assert.Single(updated).BaseObject);
        Assert.Equal("{\"condition\":{\"host\":\"R1\"},\"updateData\":{\"rack\":4},\"insertifnotMatch\":false}", server.Body("PUT", Tables + "/t-1/Rows"));
        Assert.Equal(1, Assert.Single(deleted).BaseObject);
    }

    [Fact]
    public async Task A_table_is_locked_with_a_secure_string_password_and_deleting_asks_at_high_impact()
    {
        using ModuleServer server = new();
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R13);
        NetBrainConnection connection = await ConnectAsync(client);
        using SecureString password = new();
        foreach (char c in "lock-pw") password.AppendChar(c);
        using SmaPowerShell lockTable = Command("Lock-NBAdtTable", connection);
        lockTable.AddParameter("Id", "t-1").AddParameter("Password", password).AddParameter("Annotation", "freeze").AddParameter("Confirm", false);
        using SmaPowerShell remove = Command("Remove-NBAdtTable", connection);
        remove.AddParameter("Id", "t-1").AddParameter("WhatIf");

        await InvokeAsync(lockTable);
        await InvokeAsync(remove);

        Assert.Equal("{\"enable\":true,\"lock\":{\"lockMode\":1,\"password\":\"lock-pw\",\"lockAnnotation\":\"freeze\"}}", server.Body("PUT", Tables + "/t-1/LockSettings"));
        Assert.Empty(server.Calls("DELETE", Tables + "/t-1"));
        Assert.All(new[] { typeof(Commands.RemoveNBAdtTableCommand), typeof(Commands.RemoveNBAdtColumnCommand), typeof(Commands.RemoveNBAdtRowCommand) },
            t => Assert.Equal(ConfirmImpact.High, ((CmdletAttribute)Attribute.GetCustomAttribute(t, typeof(CmdletAttribute))!).ConfirmImpact));
    }
}
