// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using Community.NetBrain.AssessmentLibrary;
using Community.NetBrain.ChangeManagement;
using Community.NetBrain.Http;
using Community.NetBrain.TafLite;
using Xunit;

namespace Community.NetBrain.Tests;

/// <summary>The extensible enums of ADR 0009 §3: each documented value, any other text kept, and none read as default.</summary>
public sealed class ExtensibleEnumTests
{
    [Fact]
    public void Each_documented_value_is_its_page_s_text()
    {
        AssertValues(
            (NetBrainAssessmentTaskStatus.NotStart, "NotStart"), (NetBrainAssessmentTaskStatus.Running, "Running"), (NetBrainAssessmentTaskStatus.Completed, "Completed"),
            (NetBrainAssessmentTaskStatus.CompletedWithWarning, "CompletedWithWarning"), (NetBrainAssessmentTaskStatus.CompletedWithError, "CompletedWithError"),
            (NetBrainAssessmentTaskStatus.Crashed, "Crashed"), (NetBrainAssessmentTaskStatus.Cancelled, "Cancelled"));
        AssertValues((NetBrainAssessmentAssetType.AssessmentFeature, "AF"), (NetBrainAssessmentAssetType.AssessmentRule, "AR"));
        AssertValues(
            (NetBrainAssessmentAssetStatus.ToBeInstalled, "ToBeInstalled"), (NetBrainAssessmentAssetStatus.Installed, "Installed"),
            (NetBrainAssessmentAssetStatus.InstalledLocalResourceModified, "InstalledLocalResourceModified"), (NetBrainAssessmentAssetStatus.ToBeUpdated, "ToBeUpdated"),
            (NetBrainAssessmentAssetStatus.InstalledNoChange, "InstalledNoChange"), (NetBrainAssessmentAssetStatus.Ignored, "Ignored"),
            (NetBrainAssessmentAssetStatus.ToBeInstalledLocalConflict, "ToBeInstalledLocalConflict"));
        AssertValues(
            (NetBrainAssessmentScopeType.AllNetwork, "AllNetwork"), (NetBrainAssessmentScopeType.FeatureDefinition, "FeatureDefinition"),
            (NetBrainAssessmentScopeType.ReferenceCluster, "ReferenceCluster"));
        AssertValues(
            (NetBrainTemplateColumnType.Text, "string"), (NetBrainTemplateColumnType.WholeNumber, "int"), (NetBrainTemplateColumnType.Number, "float"),
            (NetBrainTemplateColumnType.Boolean, "bool"), (NetBrainTemplateColumnType.Device, "device"), (NetBrainTemplateColumnType.Interface, "interface"));
        AssertValues((NetBrainIntentMapType.IntentMap, "Intent Map"), (NetBrainIntentMapType.ExternalMap, "External Map"));
    }

    [Fact]
    public void Other_text_is_kept_as_it_came_and_compares_case_ignored()
    {
        NetBrainAssessmentTaskStatus paused = NetBrainAssessmentTaskStatus.Parse(" Paused ");

        Assert.Equal("Paused", paused.ToString());
        Assert.True(paused == new NetBrainAssessmentTaskStatus("PAUSED") && paused != NetBrainAssessmentTaskStatus.Running);
        Assert.Equal(paused.GetHashCode(), new NetBrainAssessmentTaskStatus("paused").GetHashCode());
        Assert.True(paused.IsCompleted);
        Assert.False(NetBrainAssessmentTaskStatus.Parse("running").IsCompleted);
        Assert.Equal(paused, Parse<NetBrainAssessmentTaskStatus>("Paused"));
    }

    [Fact]
    public void Empty_text_is_no_value_and_default_is_the_empty_text()
    {
        Assert.False(NetBrainAssessmentAssetStatus.TryParse("  ", out NetBrainAssessmentAssetStatus none));
        Assert.Equal((default, string.Empty), (none, default(NetBrainAssessmentAssetStatus).ToString()));
        Assert.Throws<FormatException>(() => NetBrainIntentMapType.Parse(""));
        Assert.Throws<ArgumentException>(() => new NetBrainTemplateColumnType(" "));
        Assert.False(default(NetBrainAssessmentTaskStatus).IsCompleted);
    }

    [Fact]
    public void JSON_reads_any_text_keeps_none_as_default_and_writes_the_text()
    {
        JsonSerializerOptions options = new() { Converters = { new TextValueConverter<NetBrainTemplateColumnType>() } };

        Assert.Equal(NetBrainTemplateColumnType.WholeNumber, JsonSerializer.Deserialize<NetBrainTemplateColumnType>("\"INT\"", options));
        Assert.Equal(default, JsonSerializer.Deserialize<NetBrainTemplateColumnType>("null", options));
        Assert.Equal(default, JsonSerializer.Deserialize<NetBrainTemplateColumnType>("\"\"", options));
        Assert.Equal("ipv6", JsonSerializer.Deserialize<NetBrainTemplateColumnType>("\"ipv6\"", options).ToString());
        Assert.Equal("\"device\"", JsonSerializer.Serialize(NetBrainTemplateColumnType.Device, options));
        Assert.Equal("null", JsonSerializer.Serialize(default(NetBrainTemplateColumnType), options));
    }

    private static void AssertValues<T>(params (T Value, string Text)[] values)
        where T : struct, IParsable<T>, IEquatable<T>
    {
        foreach ((T value, string text) in values)
        {
            Assert.Equal(text, value.ToString());
            Assert.Equal(value, Parse<T>(text));
            Assert.Equal(value, Parse<T>(text.ToUpperInvariant()));
        }
        Assert.Equal(values.Length, values.Select(v => v.Value).Distinct().Count());
    }

    private static T Parse<T>(string text)
        where T : IParsable<T> => T.Parse(text, null);
}
