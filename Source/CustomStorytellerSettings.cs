using System;
using System.Collections.Generic;
using Verse;

namespace Lilly.CustomStoryteller
{
    public sealed class CustomStorytellerSettings : ModSettings
    {
        public static List<IncidentScheduleSettings> Schedules = new List<IncidentScheduleSettings>();
        public static List<CustomStorytellerProfile> Profiles = new List<CustomStorytellerProfile>();
        private static int nextId = 1;
        public static int SchedulerCheckIntervalTicks = 250;

        public static int AllocateId() => nextId++;

        public static string AllocateProfileDefName(string sourceDefName)
        {
            string baseName = "LillyCustom_" + sourceDefName;
            string candidate = baseName;
            int suffix = 2;
            while (Profiles.Exists(p => p != null && p.customDefName == candidate))
                candidate = baseName + "_" + suffix++;
            return candidate;
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref nextId, "nextScheduleId", 1);
            Scribe_Values.Look(ref SchedulerCheckIntervalTicks, "schedulerCheckIntervalTicks", 250);
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
                SchedulerCheckIntervalTicks = Math.Max(1, SchedulerCheckIntervalTicks);
            Scribe_Collections.Look(ref Schedules, "incidentSchedules", LookMode.Deep);
            Scribe_Collections.Look(ref Profiles, "customStorytellerProfiles", LookMode.Deep);
            if (Schedules == null) Schedules = new List<IncidentScheduleSettings>();
            if (Profiles == null) Profiles = new List<CustomStorytellerProfile>();

            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                Schedules.RemoveAll(x => x == null);
                Profiles.RemoveAll(x => x == null);
                foreach (IncidentScheduleSettings schedule in Schedules)
                    if (schedule.id >= nextId) nextId = schedule.id + 1;
            }
        }
    }

    public sealed class CustomStorytellerProfile : IExposable
    {
        public string sourceDefName;
        public string customDefName;
        public string label;
        public string description;
        public bool visible = true;
        public List<StorytellerFieldOverride> fieldOverrides = new List<StorytellerFieldOverride>();
        public bool hasCustomComponentLayout;
        public List<StorytellerComponentEntry> componentLayout = new List<StorytellerComponentEntry>();

        public CustomStorytellerProfile() { }

        public CustomStorytellerProfile(string source, string custom, string customLabel)
        {
            sourceDefName = source;
            customDefName = custom;
            label = customLabel;
        }

        public void ExposeData()
        {
            Scribe_Values.Look(ref sourceDefName, "sourceDefName");
            Scribe_Values.Look(ref customDefName, "customDefName");
            Scribe_Values.Look(ref label, "label");
            Scribe_Values.Look(ref description, "description");
            Scribe_Values.Look(ref visible, "visible", true);
            Scribe_Collections.Look(ref fieldOverrides, "fieldOverrides", LookMode.Deep);
            Scribe_Values.Look(ref hasCustomComponentLayout, "hasCustomComponentLayout", false);
            Scribe_Collections.Look(ref componentLayout, "componentLayout", LookMode.Deep);
            if (fieldOverrides == null) fieldOverrides = new List<StorytellerFieldOverride>();
            if (componentLayout == null) componentLayout = new List<StorytellerComponentEntry>();
        }
    }

    public sealed class StorytellerComponentEntry : IExposable
    {
        public int sourceIndex = -1;
        public string typeName;

        public StorytellerComponentEntry() { }

        public StorytellerComponentEntry(int sourceIndex, string typeName = null)
        {
            this.sourceIndex = sourceIndex;
            this.typeName = typeName;
        }

        public void ExposeData()
        {
            Scribe_Values.Look(ref sourceIndex, "sourceIndex", -1);
            Scribe_Values.Look(ref typeName, "typeName");
        }
    }

    public sealed class IncidentScheduleSettings : IExposable
    {
        public int id;
        public bool enabled = true;
        public string incidentDefName = "RaidEnemy";
        public int startDays;
        public int intervalDays = 10;
        public int repeatCount = 1;
        public int minDaysPassed;
        public int minColonists;

        public IncidentScheduleSettings() { }
        public IncidentScheduleSettings(int value) { id = value; }

        public void ExposeData()
        {
            Scribe_Values.Look(ref id, "id");
            Scribe_Values.Look(ref enabled, "enabled", true);
            Scribe_Values.Look(ref incidentDefName, "incidentDefName", "RaidEnemy");
            Scribe_Values.Look(ref startDays, "startDays", 0);
            Scribe_Values.Look(ref intervalDays, "intervalDays", 10);
            Scribe_Values.Look(ref repeatCount, "repeatCount", 1);
            Scribe_Values.Look(ref minDaysPassed, "minDaysPassed", 0);
            Scribe_Values.Look(ref minColonists, "minColonists", 0);
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                startDays = Math.Max(0, startDays);
                intervalDays = Math.Max(1, intervalDays);
                repeatCount = Math.Max(0, repeatCount);
                minDaysPassed = Math.Max(0, minDaysPassed);
                minColonists = Math.Max(0, minColonists);
            }
        }
    }

    public sealed class StorytellerFieldOverride : IExposable
    {
        public string path;
        public string value;

        public StorytellerFieldOverride() { }

        public StorytellerFieldOverride(string fieldPath, string fieldValue)
        {
            path = fieldPath;
            value = fieldValue;
        }

        public void ExposeData()
        {
            Scribe_Values.Look(ref path, "path");
            Scribe_Values.Look(ref value, "value");
        }
    }
}