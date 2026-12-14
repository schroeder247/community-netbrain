// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Collections;
using System.Management.Automation;
using System.Reflection;
using Xunit;

namespace Community.NetBrain.PowerShell.Tests;

/// <summary>
/// A parameter a piped record fills by property name has that property's type (ADR 0009, Consequences). PowerShell tries
/// a value binding with coercion before a name binding with coercion, so a <c>string</c> parameter that also takes the
/// pipeline by value gets the whole record's text when the property beside it is typed.
/// </summary>
public sealed class PipelineBindingTests
{
    private static readonly Type[] s_cmdlets = [.. typeof(NetBrainCmdlet).Assembly.GetTypes().Where(t => t.GetCustomAttribute<CmdletAttribute>() is not null)];

    private static readonly Type[] s_outputs = [.. s_cmdlets
        .SelectMany(c => c.GetCustomAttributes<OutputTypeAttribute>())
        .SelectMany(o => o.Type)
        .Select(t => t.Type)
        .OfType<Type>()
        .Where(t => t.Namespace?.StartsWith("Community.NetBrain", StringComparison.Ordinal) == true)
        .Distinct()];

    /// <summary>
    /// Records that share a property's name with a parameter but are never piped to it, each with the reason. Anything
    /// else that breaks a rule here is a binding bug.
    /// </summary>
    private static readonly Dictionary<string, string> s_unrelated = new(StringComparer.Ordinal)
    {
        // A plugin's folder, an API route and an LDAP group's path are not site paths.
        ["Path<-NetBrainPlugin"] = "a plugin's folder path",
        ["Path<-NetBrainEndpoint"] = "an API route",
        ["Path<-NetBrainExternalGroupMatch"] = "an LDAP group's path",
        // Copy-NBAutomationResource copies automation resources by their own path, never a site's.
        ["CopyNBAutomationResourceCommand.Path<-NetBrainSite"] = "an automation resource path",
        // An incident's or a One-IP entry's Source is where it came from, not an address or a gateway's source.
        ["Source<-NetBrainIncident"] = "where the incident came from",
        ["Source<-NetBrainOneIpEntry"] = "where NetBrain learned the entry",
        ["Source<-NetBrainDiscoveryResult"] = "the discovery method's text",
        // AAM and Path Browser keep a path's ends as NetBrain wrote them, device names included; Calculate Path takes
        // addresses, so such an end can't be calculated from as it stands.
        ["Source<-NetBrainAamPath"] = "a device name or an address, as NetBrain wrote it",
    };

    static PipelineBindingTests()
    {
        foreach (string record in new[] { "NetBrainAamPath", "NetBrainAamBatchPath", "NetBrainAamReportEntry", "NetBrainSavedPath" })
            foreach (string end in new[] { "Source", "Destination" })
                s_unrelated["StartNBPathCalculationCommand." + end + "<-" + record] = "a device name or an address, as NetBrain wrote it";
    }

    private static bool Unrelated(string cmdlet, PropertyInfo parameter, Type record) =>
        s_unrelated.ContainsKey(parameter.Name + "<-" + record.Name) || s_unrelated.ContainsKey(cmdlet + "." + parameter.Name + "<-" + record.Name);

    private static Type Element(Type type)
    {
        Type bare = Nullable.GetUnderlyingType(type) ?? type;
        if (bare.IsArray) return Element(bare.GetElementType()!);
        if (bare != typeof(string) && bare.IsGenericType && typeof(IEnumerable).IsAssignableFrom(bare)) return Element(bare.GetGenericArguments()[0]);
        return bare;
    }

    private static IEnumerable<(string Cmdlet, PropertyInfo Parameter, bool ByValue, string[] Names)> NamedParameters() =>
        from cmdlet in s_cmdlets
        from property in cmdlet.GetProperties(BindingFlags.Public | BindingFlags.Instance)
        let parameters = property.GetCustomAttributes<ParameterAttribute>().ToArray()
        where parameters.Any(p => p.ValueFromPipelineByPropertyName)
        let names = new[] { property.Name }.Concat(property.GetCustomAttribute<AliasAttribute>()?.AliasNames ?? []).ToArray()
        select (cmdlet.Name, property, parameters.Any(p => p.ValueFromPipeline), names);

    private static IEnumerable<(Type Record, PropertyInfo Property)> SameNamed(string[] names) =>
        from record in s_outputs
        from property in record.GetProperties(BindingFlags.Public | BindingFlags.Instance)
        where property.GetIndexParameters().Length == 0 && names.Contains(property.Name, StringComparer.OrdinalIgnoreCase)
        select (record, property);

    [Fact]
    public void Every_exception_names_a_record_the_module_writes() =>
        Assert.All(s_unrelated.Keys, key => Assert.Contains(s_outputs, t => t.Name == key[(key.IndexOf("<-", StringComparison.Ordinal) + 2)..]));

    [Fact]
    public void Every_output_record_is_found() => Assert.True(s_outputs.Length > 50, "Only " + s_outputs.Length + " output types were found.");

    [Fact]
    public void A_parameter_that_takes_the_pipeline_by_value_and_by_name_has_the_type_of_every_property_of_its_name()
    {
        string[] wrong = [.. from p in NamedParameters()
            where p.ByValue
            let target = Element(p.Parameter.PropertyType)
            where target != typeof(object) && target != typeof(PSObject)
            from source in SameNamed(p.Names)
            where !Unrelated(p.Cmdlet, p.Parameter, source.Record) && !target.IsAssignableFrom(Element(source.Property.PropertyType))
            select p.Cmdlet + " -" + p.Parameter.Name + " (" + target.Name + ") takes " + source.Record.Name + "." + source.Property.Name + " (" + Element(source.Property.PropertyType).Name + ")"];

        Assert.True(wrong.Length == 0, string.Join(Environment.NewLine, wrong));
    }

    [Fact]
    public void A_typed_parameter_filled_by_name_is_never_given_text_where_the_SDK_has_a_type()
    {
        string[] wrong = [.. from p in NamedParameters()
            let target = Element(p.Parameter.PropertyType)
            where target != typeof(string) && target != typeof(object) && target != typeof(PSObject) && !target.IsEnum
            from source in SameNamed(p.Names)
            where !Unrelated(p.Cmdlet, p.Parameter, source.Record)
            let given = Element(source.Property.PropertyType)
            where !target.IsAssignableFrom(given) && !(target.IsValueType && given == typeof(string) && target.Namespace == "System")
            select p.Cmdlet + " -" + p.Parameter.Name + " (" + target.Name + ") takes " + source.Record.Name + "." + source.Property.Name + " (" + given.Name + ")"];

        Assert.True(wrong.Length == 0, string.Join(Environment.NewLine, wrong));
    }
}
