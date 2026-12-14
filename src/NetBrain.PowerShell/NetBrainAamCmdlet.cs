// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Collections;
using System.Globalization;
using System.Management.Automation;
using Community.NetBrain.Aam;
using Community.NetBrain.Services;

namespace Community.NetBrain.PowerShell;

/// <summary>The base of the AAM commands: the R12 or later service they need, and devices and options read from hashtables.</summary>
public abstract class NetBrainAamCmdlet : NetBrainServerCmdlet
{
    private protected NetBrainAamCmdlet()
    {
    }

    /// <summary>Answers the AAM calls, or writes that the server's release is older than R12.</summary>
    private protected NetBrainAamClient? Aam(string what) => Require<NetBrainR12Service>(what)?.Aam;

    /// <summary>Reads a device: a name (NetBrain's default weight) or a hashtable with DeviceName and Weight.</summary>
    private protected static NetBrainAamDevice ReadDevice(object value) => Unwrap(value) switch
    {
        IDictionary table => new()
        {
            DeviceName = Text(Entry(table, "DeviceName") ?? Entry(table, "Name") ?? throw new PSArgumentException("A device's hashtable needs a DeviceName.")),
            Weight = Entry(table, "Weight") is { } weight ? Convert.ToInt32(Unwrap(weight), CultureInfo.InvariantCulture) : null,
        },
        var name => new() { DeviceName = Text(name) },
    };

    /// <summary>Reads advanced path options from a hashtable: UseSettingType, DebugMode, ContinueWhenDeniedByAcl, ContinueWhenDeniedByPolicy, CalculateL3ActivePath, UseCommandsWithArguments, EnablePathFixup, ExpertSettings.</summary>
    private protected static NetBrainAamPathOptions? ReadOptions(IDictionary? table)
    {
        if (table is null) return null;
        string[] known = ["UseSettingType", "DebugMode", "ContinueWhenDeniedByAcl", "ContinueWhenDeniedByPolicy", "CalculateL3ActivePath", "UseCommandsWithArguments", "EnablePathFixup", "ExpertSettings"];
        foreach (object key in table.Keys)
            if (!known.Contains(Text(key), StringComparer.OrdinalIgnoreCase)) throw new PSArgumentException("Unknown path option '" + Text(key) + "'; known: " + string.Join(", ", known) + ".");
        bool? Flag(string name) => Entry(table, name) is { } v ? LanguagePrimitives.IsTrue(Unwrap(v)) : null;
        return new()
        {
            UseSettingType = Entry(table, "UseSettingType") is { } type ? Convert.ToInt32(Unwrap(type), CultureInfo.InvariantCulture) : null,
            DebugMode = Flag("DebugMode"),
            ContinueWhenDeniedByAcl = Flag("ContinueWhenDeniedByAcl"),
            ContinueWhenDeniedByPolicy = Flag("ContinueWhenDeniedByPolicy"),
            CalculateL3ActivePath = Flag("CalculateL3ActivePath"),
            UseCommandsWithArguments = Flag("UseCommandsWithArguments"),
            EnablePathFixup = Flag("EnablePathFixup"),
            ExpertSettings = Entry(table, "ExpertSettings") is { } expert ? Text(expert) : null,
        };
    }

    private protected static object? Unwrap(object? value) => value is PSObject wrapped ? wrapped.BaseObject : value;

    private static object? Entry(IDictionary table, string key) =>
        table.Keys.Cast<object>().FirstOrDefault(k => string.Equals(Convert.ToString(Unwrap(k), CultureInfo.InvariantCulture), key, StringComparison.OrdinalIgnoreCase)) is { } found ? table[found] : null;

    private protected static string Text(object? value) =>
        Convert.ToString(Unwrap(value), CultureInfo.InvariantCulture) is { Length: > 0 } text ? text : throw new PSArgumentException("A name or value is empty.");
}
