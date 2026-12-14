// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Plugins;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Creates a scheduled plugin task, or updates the one with -Id (R13).</para>
/// <para type="description">-PluginPath takes plugins' full paths, as Get-NBPlugin writes them. -Frequency picks Once, Hourly, Daily, Weekly or Monthly; -At gives the times of day (one for Once and Hourly), -Every every how many hours, days or weeks, -DayOfWeek the days of a weekly task, -Month and -DayOfMonth those of a monthly one. -TimeZone is a Windows time zone id, such as 'Eastern Standard Time', or an IANA one this machine can turn into it. Without -Id a new task is created under a new id. Writes the task as NetBrain saved it: check its frequency.</para>
/// </summary>
[Cmdlet(VerbsCommon.Set, "NBPluginSchedule", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(NetBrainSchedulePluginTask))]
public sealed class SetNBPluginScheduleCommand : NetBrainR13Cmdlet
{
    /// <summary><para type="description">The task's id, to update it; a new id when left out.</para></summary>
    [Parameter(ValueFromPipelineByPropertyName = true)]
    public string? Id { get; set; }

    /// <summary><para type="description">The task's name.</para></summary>
    [Parameter(Mandatory = true, Position = 0)]
    public string Name { get; set; } = string.Empty;

    /// <summary><para type="description">The plugins' full paths.</para></summary>
    [Parameter(Mandatory = true)]
    public string[] PluginPath { get; set; } = [];

    /// <summary><para type="description">The text each plugin gets.</para></summary>
    [Parameter]
    public string? Input { get; set; }

    /// <summary><para type="description">Runs the plugins in parallel.</para></summary>
    [Parameter]
    public SwitchParameter Parallel { get; set; }

    /// <summary><para type="description">Saves the task disabled.</para></summary>
    [Parameter]
    public SwitchParameter Disabled { get; set; }

    /// <summary><para type="description">The task's description.</para></summary>
    [Parameter]
    public string? Description { get; set; }

    /// <summary><para type="description">The time zone: a Windows id, such as 'Eastern Standard Time'.</para></summary>
    [Parameter(Mandatory = true)]
    public string TimeZone { get; set; } = string.Empty;

    /// <summary><para type="description">The first day.</para></summary>
    [Parameter(Mandatory = true)]
    public DateTime StartDate { get; set; }

    /// <summary><para type="description">The last day, if any.</para></summary>
    [Parameter]
    public DateTime? EndDate { get; set; }

    /// <summary><para type="description">Once, Hourly, Daily, Weekly or Monthly.</para></summary>
    [Parameter(Mandatory = true)]
    public NetBrainPluginFrequencyType Frequency { get; set; }

    /// <summary><para type="description">The times of day, such as '08:00'.</para></summary>
    [Parameter(Mandatory = true)]
    public TimeOnly[] At { get; set; } = [];

    /// <summary><para type="description">Every how many hours, days or weeks.</para></summary>
    [Parameter]
    [ValidateRange(1, 1000)]
    public int Every { get; set; } = 1;

    /// <summary><para type="description">The days of a weekly task.</para></summary>
    [Parameter]
    public DayOfWeek[]? DayOfWeek { get; set; }

    /// <summary><para type="description">The months of a monthly task, 1 to 12.</para></summary>
    [Parameter]
    public int[]? Month { get; set; }

    /// <summary><para type="description">The day of the month of a monthly task, 1 to 31.</para></summary>
    [Parameter]
    [ValidateRange(1, 31)]
    public int? DayOfMonth { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        NetBrainPluginSchedule schedule;
        try
        {
            NetBrainPluginFrequency frequency = Frequency switch
            {
                NetBrainPluginFrequencyType.Once => NetBrainPluginFrequency.Once(One()),
                NetBrainPluginFrequencyType.Hourly => NetBrainPluginFrequency.Hourly(Every, One()),
                NetBrainPluginFrequencyType.Daily => NetBrainPluginFrequency.Daily(Every, At),
                NetBrainPluginFrequencyType.Weekly => NetBrainPluginFrequency.Weekly(Every, DayOfWeek ?? throw new PSArgumentException("A weekly task needs -DayOfWeek."), At),
                NetBrainPluginFrequencyType.Monthly => NetBrainPluginFrequency.Monthly(DayOfMonth ?? throw new PSArgumentException("A monthly task needs -DayOfMonth."),
                    Month ?? throw new PSArgumentException("A monthly task needs -Month."), At),
                _ => throw new PSArgumentException("Unknown frequency " + Frequency + "."),
            };
            schedule = NetBrainPluginSchedule.Starting(DateOnly.FromDateTime(StartDate), TimeZone, frequency, EndDate is { } end ? DateOnly.FromDateTime(end) : null);
        }
        catch (Exception e) when (e is ArgumentException or TimeZoneNotFoundException or InvalidTimeZoneException)
        {
            WriteError(new ErrorRecord(e, "BadSchedule", ErrorCategory.InvalidArgument, null));
            return;
        }
        if (R13("Set-NBPluginSchedule") is not { } r13) return;
        string id = Id ?? Guid.NewGuid().ToString();
        if (!ShouldProcess(Name, Id is null ? "Create the scheduled plugin task" : "Update scheduled plugin task " + id)) return;
        string? input = Input;
        NetBrainSchedulePluginTask task = new()
        {
            Id = id,
            Name = Name,
            Enabled = !Disabled,
            Description = Description,
            Schedule = schedule,
            PluginGroup = new() { IsParallel = Parallel ? true : null, Plugins = [.. PluginPath.Select(p => new NetBrainScheduledPlugin { Path = p, Input = input, Enabled = true })] },
        };
        _ = TryWrite(ct => r13.Plugins.SetScheduleTaskAsync(task, ct), Name);
    }

    private TimeOnly One() => At.Length == 1 ? At[0] : throw new PSArgumentException("A once or hourly task takes one -At time.");
}
