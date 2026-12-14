// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Collections;
using System.Globalization;
using System.Linq.Expressions;
using System.Net;
using System.Reflection;
using Community.NetBrain.Http;

namespace Community.NetBrain.Devices;

/// <summary>
/// Translates a LINQ condition on <see cref="NetBrainDevice"/> into what NetBrain's device list filters by. Anything
/// else is refused, never filtered here: a list of every device would otherwise be fetched to find a few.
/// </summary>
internal static class NetBrainDeviceFilter
{
    private const string Supported = "NetBrain filters devices by equality (==) on Hostname, ManagementIp, DeviceType, Vendor, Model, "
        + "SoftwareVersion, SerialNumber, Site, Location, Contact, Description, AssetTag, Layer or GetAttribute(name), joined by &&, "
        + "and by list.Contains(d.Hostname) or list.Contains(d.ManagementIp). Filter anything else from the results with LINQ.";

    private static readonly Dictionary<string, string> s_attributes = new(StringComparer.Ordinal)
    {
        [nameof(NetBrainDevice.DeviceType)] = "subTypeName",
        [nameof(NetBrainDevice.Vendor)] = "vendor",
        [nameof(NetBrainDevice.Model)] = "model",
        [nameof(NetBrainDevice.SoftwareVersion)] = "ver",
        [nameof(NetBrainDevice.SerialNumber)] = "sn",
        [nameof(NetBrainDevice.Site)] = "site",
        [nameof(NetBrainDevice.Location)] = "loc",
        [nameof(NetBrainDevice.Contact)] = "contact",
        [nameof(NetBrainDevice.Description)] = "descr",
        [nameof(NetBrainDevice.AssetTag)] = "assetTag",
        [nameof(NetBrainDevice.Layer)] = "layer",
    };

    public static NetBrainDeviceQuery Apply(NetBrainDeviceQuery query, Expression<Func<NetBrainDevice, bool>> predicate) =>
        Visit(query, predicate.Body, predicate.Parameters[0]);

    private static NetBrainDeviceQuery Visit(NetBrainDeviceQuery query, Expression node, ParameterExpression device) => node switch
    {
        BinaryExpression { NodeType: ExpressionType.AndAlso } both => Visit(Visit(query, both.Left, device), both.Right, device),
        BinaryExpression { NodeType: ExpressionType.Equal } equal => Equality(query, equal, device),
        MethodCallExpression { Method.Name: nameof(Enumerable.Contains) } contains => Contains(query, contains, device),
        _ => throw new NotSupportedException("'" + node + "' cannot be sent to NetBrain. " + Supported),
    };

    private static NetBrainDeviceQuery Equality(NetBrainDeviceQuery query, BinaryExpression equal, ParameterExpression device)
    {
        (Expression field, Expression value) = Uses(equal.Left, device) ? (equal.Left, equal.Right) : (equal.Right, equal.Left);
        if (Uses(value, device)) throw new NotSupportedException("'" + equal + "' compares two fields of the device. " + Supported);
        string text = Text(Evaluate(value)) ?? throw new NotSupportedException("'" + equal + "' compares with null. " + Supported);
        return Strip(field) switch
        {
            MemberExpression { Member.Name: nameof(NetBrainDevice.Hostname) } m when m.Expression == device => query.WithHostname(text),
            MemberExpression { Member.Name: nameof(NetBrainDevice.ManagementIp) } m when m.Expression == device => query.WithManagementIp(Address(Evaluate(value), equal)),
            MemberExpression m when m.Expression == device && s_attributes.TryGetValue(m.Member.Name, out string? attribute) => query.WithAttribute(attribute, text),
            MethodCallExpression { Method.Name: nameof(NetBrainDevice.GetAttribute) } call when call.Object == device =>
                query.WithAttribute(Text(Evaluate(call.Arguments[0])) ?? throw new NotSupportedException("An attribute name cannot be null."), text),
            _ => throw new NotSupportedException("'" + equal + "' cannot be sent to NetBrain. " + Supported),
        };
    }

    private static NetBrainDeviceQuery Contains(NetBrainDeviceQuery query, MethodCallExpression call, ParameterExpression device)
    {
        // list.Contains(d.Hostname) as an instance call, or Enumerable.Contains(list, d.Hostname) as an extension.
        (Expression? list, Expression item) = call.Object is not null ? (call.Object, call.Arguments[0]) : (call.Arguments[0], call.Arguments[1]);
        if (Uses(list, device) || Evaluate(list) is not IEnumerable values)
            throw new NotSupportedException("'" + call + "' cannot be sent to NetBrain. " + Supported);
        string[] texts = [.. values.Cast<object?>().Select(Text).OfType<string>()];
        return Strip(item) switch
        {
            MemberExpression { Member.Name: nameof(NetBrainDevice.Hostname) } m when m.Expression == device => query.WithHostname(texts),
            MemberExpression { Member.Name: nameof(NetBrainDevice.ManagementIp) } m when m.Expression == device => query.WithManagementIp([.. values.Cast<object?>().Select(v => Address(v, call))]),
            _ => throw new NotSupportedException("'" + call + "' cannot be sent to NetBrain. " + Supported),
        };
    }

    private static IPAddress Address(object? value, Expression node) => value as IPAddress ?? NetBrainValues.Address(Text(value))
        ?? throw new NotSupportedException("'" + node + "' compares the management address with something that is not an address. " + Supported);

    private static Expression Strip(Expression node) => node is UnaryExpression { NodeType: ExpressionType.Convert } convert ? Strip(convert.Operand) : node;

    private static bool Uses(Expression node, ParameterExpression device) => node switch
    {
        ParameterExpression p => p == device,
        MemberExpression m => m.Expression is not null && Uses(m.Expression, device),
        MethodCallExpression c => (c.Object is not null && Uses(c.Object, device)) || c.Arguments.Any(a => Uses(a, device)),
        UnaryExpression u => Uses(u.Operand, device),
        BinaryExpression b => Uses(b.Left, device) || Uses(b.Right, device),
        _ => false,
    };

    /// <summary>
    /// Answers the value of an expression that does not involve the device: a constant, or a captured variable or one of
    /// its fields or properties. Nothing is compiled, so this works where dynamic code cannot run.
    /// </summary>
    private static object? Evaluate(Expression node) => Strip(node) switch
    {
        ConstantExpression constant => constant.Value,
        MemberExpression { Member: FieldInfo field } member => field.GetValue(member.Expression is null ? null : Evaluate(member.Expression)),
        MemberExpression { Member: PropertyInfo property } member => property.GetValue(member.Expression is null ? null : Evaluate(member.Expression)),
        NewArrayExpression array => array.Expressions.Select(Evaluate).ToArray(),
        // C# 14 binds list.Contains(x) on an array to MemoryExtensions.Contains through an implicit span conversion.
        MethodCallExpression { Method.Name: "op_Implicit", Arguments.Count: 1 } conversion => Evaluate(conversion.Arguments[0]),
        _ => throw new NotSupportedException("'" + node + "' is not a value NetBrain can be sent; compute it into a variable first."),
    };

    private static string? Text(object? value) => value switch
    {
        null => null,
        string s => s,
        IFormattable f => f.ToString(null, CultureInfo.InvariantCulture),
        _ => value.ToString(),
    };
}
