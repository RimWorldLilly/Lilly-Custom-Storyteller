using System;
using System.Collections.Generic;
using Verse;
namespace Lilly.CustomStoryteller
{
 public sealed class CustomStorytellerSettings:ModSettings
 {
  public static List<IncidentScheduleSettings> Schedules=new List<IncidentScheduleSettings>(); private static int nextId=1;
  public static int AllocateId()=>nextId++;
  public override void ExposeData(){base.ExposeData();Scribe_Values.Look(ref nextId,"nextScheduleId",1);Scribe_Collections.Look(ref Schedules,"incidentSchedules",LookMode.Deep);if(Schedules==null)Schedules=new List<IncidentScheduleSettings>();if(Scribe.mode==LoadSaveMode.PostLoadInit){Schedules.RemoveAll(x=>x==null);foreach(var s in Schedules)if(s.id>=nextId)nextId=s.id+1;}}
 }
 public sealed class IncidentScheduleSettings:IExposable
 {
  public int id; public bool enabled=true; public string incidentDefName="RaidEnemy"; public int startDays; public int intervalDays=10; public int repeatCount=1; public int minDaysPassed; public int minColonists;
  public IncidentScheduleSettings(){} public IncidentScheduleSettings(int value){id=value;}
  public void ExposeData(){Scribe_Values.Look(ref id,"id");Scribe_Values.Look(ref enabled,"enabled",true);Scribe_Values.Look(ref incidentDefName,"incidentDefName","RaidEnemy");Scribe_Values.Look(ref startDays,"startDays",0);Scribe_Values.Look(ref intervalDays,"intervalDays",10);Scribe_Values.Look(ref repeatCount,"repeatCount",1);Scribe_Values.Look(ref minDaysPassed,"minDaysPassed",0);Scribe_Values.Look(ref minColonists,"minColonists",0);if(Scribe.mode==LoadSaveMode.PostLoadInit){startDays=Math.Max(0,startDays);intervalDays=Math.Max(0,intervalDays);repeatCount=Math.Max(0,repeatCount);minDaysPassed=Math.Max(0,minDaysPassed);minColonists=Math.Max(0,minColonists);}}
 }
}