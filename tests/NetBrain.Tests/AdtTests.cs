// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Adt;
using Community.NetBrain.Services;
using Xunit;

namespace Community.NetBrain.Tests;

public sealed class AdtTests
{
    private const string Tables = "/V3/CMDB/ADT/Manual/Tables";
    private const string TableInfo = "\"tableInfo\":{\"id\":\"8c90\",\"name\":\"New ADT Test\",\"location\":\"Shared Tables/New ADT Test\",\"description\":\"test\","
        + "\"columns\":[{\"columnName\":\"column1\",\"displayName\":\"Column1\",\"dataType\":\"String\",\"candidateValue\":[\"value1\",\"value2\"]}],\"rows\":[{\"column1\":\"a\"}]}";

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static async Task<NetBrainAdtClient> AdtAsync(NetBrainClient client) => (await client.GetServiceAsync<NetBrainR12Service>(Ct)).Adt;

    [Fact]
    public async Task A_table_is_created_and_read_from_tableInfo_by_id_in_the_path_or_by_path_in_the_query()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", Tables, _ => FakeNetBrain.Ok(TableInfo));
        fake.On("GET", Tables + "/8c90", _ => FakeNetBrain.Ok(TableInfo));
        fake.On("GET", Tables, _ => FakeNetBrain.Ok(TableInfo));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainAdtClient adt = await AdtAsync(client);

        NetBrainAdtTable created = await adt.CreateTableAsync(new()
        {
            Name = "New ADT Test",
            Location = "/Shared Tables",
            Description = "test",
            Columns = [new() { ColumnName = "column1", DisplayName = "Column1", DataType = "String", CandidateValues = ["value1", "value2"] }],
        }, Ct);
        NetBrainAdtTable byId = await adt.GetTableAsync("8c90", Ct);
        await adt.GetTableByPathAsync("Shared Tables/New ADT Test", Ct);

        Assert.Equal("{\"name\":\"New ADT Test\",\"location\":\"/Shared Tables\",\"description\":\"test\",\"columns\":[{\"columnName\":\"column1\",\"displayName\":\"Column1\",\"dataType\":\"String\",\"candidateValue\":[\"value1\",\"value2\"]}]}",
            fake.Calls("POST", Tables).Single().Body);
        Assert.Equal(("8c90", "Shared Tables/New ADT Test", "Column1"), (created.Id, created.Location, created.Columns.Single().DisplayName));
        Assert.Equal("a", byId.Rows.Single().GetProperty("column1").GetString());
        Assert.Equal("Shared Tables/New ADT Test", Assert.Single(fake.Calls("GET", Tables).Single().QueryValues("path")));
        await Assert.ThrowsAsync<ArgumentException>(() => adt.CreateTableAsync(new() { Name = "x", Location = "/Shared Tables" }, Ct));
    }

    [Fact]
    public async Task Rows_are_added_updated_and_deleted_with_typed_values_and_the_update_s_outcome_read()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", Tables + "/t-1/Rows", _ => FakeNetBrain.Ok("\"count\":2"));
        fake.On("PUT", Tables + "/t-1/Rows", _ => FakeNetBrain.Ok("\"result\":\"Insert\",\"count\":1"));
        fake.On("DELETE", Tables + "/t-1/Rows", _ => FakeNetBrain.Ok("\"count\":2"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R12).Build();
        NetBrainAdtClient adt = await AdtAsync(client);

        int added = await adt.AddRowsAsync("t-1", [new Dictionary<string, object?> { ["column1"] = "test", ["count"] = 3, ["up"] = true }, new Dictionary<string, object?> { ["column1"] = "test1", ["hosts"] = new[] { "R1", "R2" } }], Ct);
        NetBrainAdtRowUpdate update = await adt.UpdateRowsAsync("t-1", new Dictionary<string, object?> { ["column1"] = "test" }, new Dictionary<string, object?> { ["column1"] = "test1" }, insertIfNotMatched: true, Ct);
        int deleted = await adt.DeleteRowsAsync("t-1", new Dictionary<string, object?> { ["column1"] = "test1" }, Ct);

        Assert.Equal((2, NetBrainAdtUpdateOutcome.Inserted, 1, 2), (added, update.Outcome, update.Count, deleted));
        Assert.Equal("{\"rowDatas\":[{\"column1\":\"test\",\"count\":3,\"up\":true},{\"column1\":\"test1\",\"hosts\":[\"R1\",\"R2\"]}]}", fake.Calls("POST", Tables + "/t-1/Rows").Single().Body);
        Assert.Equal("{\"condition\":{\"column1\":\"test\"},\"updateData\":{\"column1\":\"test1\"},\"insertifnotMatch\":true}", fake.Calls("PUT", Tables + "/t-1/Rows").Single().Body);
        Assert.Equal("{\"condition\":{\"column1\":\"test1\"}}", fake.Calls("DELETE", Tables + "/t-1/Rows").Single().Body);
        await Assert.ThrowsAsync<ArgumentException>(() => adt.DeleteRowsAsync("t-1", new Dictionary<string, object?>(), Ct));
    }

    [Fact]
    public async Task Columns_are_added_and_deleted_and_a_table_locked_with_a_password_it_never_prints_and_unlocked()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", Tables + "/t-1/Columns", _ => FakeNetBrain.Ok("\"count\":1"));
        fake.On("DELETE", Tables + "/t-1/Columns/ABC 1", _ => FakeNetBrain.Ok());
        fake.On("PUT", Tables + "/t-1/LockSettings", _ => FakeNetBrain.Ok());
        fake.On("PUT", Tables + "/t-1/unLock", _ => FakeNetBrain.Ok());
        fake.On("DELETE", Tables + "/t-1", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainAdtClient adt = await AdtAsync(client);
        NetBrainAdtLock settings = new() { Password = "s3cret-lock", Annotation = "freeze" };

        int columns = await adt.AddColumnsAsync("t-1", [new() { ColumnName = "ABC1", DisplayName = "ABC1", DataType = "Int" }], Ct);
        await adt.DeleteColumnAsync("t-1", "ABC 1", Ct);
        await adt.LockAsync("t-1", settings, Ct);
        await adt.LockAsync("t-1", new NetBrainAdtLock(), Ct);
        await adt.UnlockAsync("t-1", cancellationToken: Ct);
        await adt.DeleteTableAsync("t-1", Ct);

        Assert.Equal(1, columns);
        Assert.Equal("{\"columns\":[{\"columnName\":\"ABC1\",\"displayName\":\"ABC1\",\"dataType\":\"Int\",\"candidateValue\":[]}]}", fake.Calls("POST", Tables + "/t-1/Columns").Single().Body);
        Assert.Equal("{\"enable\":true,\"lock\":{\"lockMode\":1,\"password\":\"s3cret-lock\",\"lockAnnotation\":\"freeze\"}}", fake.Calls("PUT", Tables + "/t-1/LockSettings")[0].Body);
        Assert.Equal("{\"enable\":true,\"lock\":{\"lockMode\":0}}", fake.Calls("PUT", Tables + "/t-1/LockSettings")[1].Body);
        Assert.Equal("{}", fake.Calls("PUT", Tables + "/t-1/unLock").Single().Body);
        Assert.DoesNotContain("s3cret", settings.ToString(), StringComparison.Ordinal);
        Assert.Single(fake.Calls("DELETE", Tables + "/t-1/Columns/ABC 1"));
        Assert.Single(fake.Calls("DELETE", Tables + "/t-1"));
    }

    [Fact]
    public async Task A_table_handle_makes_no_call_until_asked_and_then_sends_its_id_to_each_call()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", Tables + "/t-1", _ => FakeNetBrain.Ok(TableInfo));
        fake.On("POST", Tables + "/t-1/Rows", _ => FakeNetBrain.Ok("\"count\":1"));
        fake.On("PUT", Tables + "/t-1/Rows", _ => FakeNetBrain.Ok("\"result\":\"Update\",\"count\":1"));
        fake.On("DELETE", Tables + "/t-1/Rows", _ => FakeNetBrain.Ok("\"count\":1"));
        fake.On("POST", Tables + "/t-1/Columns", _ => FakeNetBrain.Ok("\"count\":1"));
        fake.On("DELETE", Tables + "/t-1/Columns/c2", _ => FakeNetBrain.Ok());
        fake.On("PUT", Tables + "/t-1/LockSettings", _ => FakeNetBrain.Ok());
        fake.On("PUT", Tables + "/t-1/unLock", _ => FakeNetBrain.Ok());
        fake.On("DELETE", Tables + "/t-1", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainAdtClient adt = await AdtAsync(client);
        int before = fake.Requests.Count;

        NetBrainAdtTableClient table = adt["t-1"];

        Assert.Equal(before, fake.Requests.Count);
        Assert.Equal("t-1", table.ToString());
        Assert.Throws<ArgumentException>(() => adt[" "]);
        Assert.Equal("8c90", (await table.GetAsync(Ct)).Id);
        Assert.Equal("8c90", (await table.FindAsync(Ct))?.Id);
        Assert.Equal(1, await table.AddRowsAsync([new Dictionary<string, object?> { ["column1"] = "b" }], Ct));
        Assert.Equal(NetBrainAdtUpdateOutcome.Updated, (await table.UpdateRowsAsync(new Dictionary<string, object?> { ["column1"] = "b" }, new Dictionary<string, object?> { ["column1"] = "c" }, cancellationToken: Ct)).Outcome);
        Assert.Equal(1, await table.DeleteRowsAsync(new Dictionary<string, object?> { ["column1"] = "c" }, Ct));
        Assert.Equal(1, await table.AddColumnsAsync([new() { ColumnName = "c2", DisplayName = "C2", DataType = "Int" }], Ct));
        await table.DeleteColumnAsync("c2", Ct);
        await table.LockAsync(new NetBrainAdtLock(), Ct);
        await table.UnlockAsync(cancellationToken: Ct);
        await table.DeleteAsync(Ct);
        Assert.Equal(11, fake.Requests.Count - before);
    }

    [Fact]
    public async Task A_table_NetBrain_has_not_is_null_to_Find_and_an_error_to_Get()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", Tables + "/ghost", _ => FakeNetBrain.Ok());
        fake.On("GET", Tables, _ => FakeNetBrain.Refuse(791006, "ADT does not exist."));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainAdtClient adt = await AdtAsync(client);

        Assert.Null(await adt["ghost"].FindAsync(Ct));
        NetBrainNotFoundException missing = await Assert.ThrowsAsync<NetBrainNotFoundException>(() => adt.GetTableAsync("ghost", Ct));
        Assert.Contains("ghost", missing.Message, StringComparison.Ordinal);
        Assert.Null(await adt.FindTableByPathAsync("Shared Tables/Ghost", Ct));
        NetBrainApiException refused = await Assert.ThrowsAsync<NetBrainApiException>(() => adt.GetTableByPathAsync("Shared Tables/Ghost", Ct));
        Assert.Equal(NetBrainApiErrorKind.NotFound, refused.Kind);
    }

    [Fact]
    public async Task A_column_without_its_name_display_name_or_data_type_is_refused_before_sending()
    {
        using FakeNetBrain fake = new();
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainAdtClient adt = await AdtAsync(client);
        int before = fake.Requests.Count;

        await Assert.ThrowsAsync<ArgumentException>(() => adt.AddColumnsAsync("t-1", [new() { ColumnName = "c1", DisplayName = "C1" }], Ct));
        await Assert.ThrowsAsync<ArgumentException>(() => adt.CreateTableAsync(new() { Name = "x", Location = "/Shared Tables", Columns = [new() { DataType = "String" }] }, Ct));
        Assert.Equal(before, fake.Requests.Count);
    }
}
