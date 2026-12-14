// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Collections.Concurrent;
using System.Management.Automation.Runspaces;
using System.Runtime.CompilerServices;

namespace Community.NetBrain.PowerShell;

/// <summary>
/// The connections of one runspace, and which is current. There is no static per-session state: each runspace (a
/// window, a job, a thread job) has its own. Every live connection is also known module-wide, so the module can sign
/// them all out when PowerShell exits.
/// </summary>
internal sealed class NetBrainContext
{
    private static readonly ConditionalWeakTable<Runspace, NetBrainContext> s_contexts = new();
    private static readonly ConcurrentDictionary<NetBrainConnection, byte> s_live = new();
    private readonly Lock _gate = new();
    private readonly Dictionary<string, NetBrainConnection> _connections = new(StringComparer.OrdinalIgnoreCase);

    public NetBrainConnection? Current { get; private set; }

    public static ICollection<NetBrainConnection> Live => s_live.Keys;

    public static NetBrainContext Of(Runspace? runspace) =>
        runspace is null ? new NetBrainContext() : s_contexts.GetValue(runspace, static _ => new NetBrainContext());

    public IReadOnlyList<NetBrainConnection> Connections
    {
        get
        {
            lock (_gate) return [.. _connections.Values];
        }
    }

    public NetBrainConnection? Find(string name)
    {
        lock (_gate) return _connections.GetValueOrDefault(name);
    }

    /// <summary>Adds a connection, replacing one of the same name (which is answered so the caller can close it).</summary>
    public NetBrainConnection? Add(NetBrainConnection connection, bool makeCurrent)
    {
        NetBrainConnection? replaced;
        lock (_gate)
        {
            replaced = _connections.GetValueOrDefault(connection.Name);
            _connections[connection.Name] = connection;
            if (makeCurrent || Current is null || ReferenceEquals(Current, replaced)) Current = connection;
        }
        s_live[connection] = 0;
        if (replaced is not null) s_live.TryRemove(replaced, out _);
        return replaced;
    }

    public void Remove(NetBrainConnection connection)
    {
        lock (_gate)
        {
            if (_connections.TryGetValue(connection.Name, out NetBrainConnection? held) && ReferenceEquals(held, connection))
                _connections.Remove(connection.Name);
            if (ReferenceEquals(Current, connection)) Current = _connections.Values.FirstOrDefault();
        }
        s_live.TryRemove(connection, out _);
    }

    /// <summary>Forgets every connection of this runspace, and answers them so the caller can sign them out.</summary>
    public IReadOnlyList<NetBrainConnection> RemoveAll()
    {
        NetBrainConnection[] removed;
        lock (_gate)
        {
            removed = [.. _connections.Values];
            _connections.Clear();
            Current = null;
        }
        foreach (NetBrainConnection connection in removed) s_live.TryRemove(connection, out _);
        return removed;
    }

    public void MakeCurrent(NetBrainConnection connection)
    {
        lock (_gate) Current = connection;
    }
}
