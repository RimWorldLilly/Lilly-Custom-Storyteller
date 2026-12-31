using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;
namespace Lilly.CustomStoryteller
{
 public sealed class CustomStorytellerGameComponent:GameComponent
 {
  private List<IncidentScheduleProgress> progress=new List<IncidentScheduleProgress>(); private int lastCheckTick;
  public CustomStorytellerGameComponent(Game game){}
  public override void ExposeData(){base.ExposeData();Scribe_Collections.Look(ref progress,"lillyIncidentScheduleProgress",LookMode.Deep);if(progress==null)progress=new List<IncidentScheduleProgress>();if(Scribe.mode==LoadSaveMode.PostLoadInit)progress.RemoveAll(x=>x==null);}
  public override void GameComponentTick()
  {
   base.GameComponentTick();int now=Find.TickManager.TicksGame;if(now-lastCheckTick<CustomStorytellerSettings.SchedulerCheckIntervalTicks)return;lastCheckTick=now;
   foreach(IncidentScheduleSettings s in CustomStorytellerSettings.Schedules)
   {
    if(s==null||!s.enabled)continue;IncidentScheduleProgress p=GetProgress(s);
    if(!p.initialized){p.initialized=true;p.nextFireTick=TickAfterDays(now,s.startDays);}
    if(p.completed||now<p.nextFireTick||(s.repeatCount>0&&p.successfulRuns>=s.repeatCount))continue;
    if(GenDate.DaysPassedSinceSettle<s.minDaysPassed||PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonists.Count<s.minColonists)continue;
    IncidentDef def=DefDatabase<IncidentDef>.GetNamedSilentFail(s.incidentDefName);if(def==null)continue;
    Map map=Find.Maps.FirstOrDefault(m=>m.IsPlayerHome);if(map==null)continue;
    IncidentParms parms=StorytellerUtility.DefaultParmsNow(def.category,map);
    if(Find.Storyteller.TryFire(new FiringIncident(def,null,parms)))
    {p.successfulRuns++;p.nextFireTick=TickAfterDays(now,System.Math.Max(1,s.intervalDays));if(s.repeatCount>0&&p.successfulRuns>=s.repeatCount)p.completed=true;}
   }
  }
  private static int TickAfterDays(int currentTick,int days)
  {
   long targetTick=(long)currentTick+(long)System.Math.Max(0,days)*GenDate.TicksPerDay;
   return targetTick>=int.MaxValue?int.MaxValue:(int)targetTick;
  }
  private IncidentScheduleProgress GetProgress(IncidentScheduleSettings s){var p=progress.FirstOrDefault(x=>x.scheduleId==s.id);if(p==null){p=new IncidentScheduleProgress{scheduleId=s.id};progress.Add(p);}return p;}
  public void ResetProgress(){progress.Clear();lastCheckTick=0;Messages.Message("커스텀 이벤트 실행 기록을 초기화했습니다.",MessageTypeDefOf.PositiveEvent,false);}
 }
 public sealed class IncidentScheduleProgress:IExposable
 {
  public int scheduleId;public int nextFireTick;public int successfulRuns;public bool initialized;public bool completed;
  public void ExposeData(){Scribe_Values.Look(ref scheduleId,"scheduleId");Scribe_Values.Look(ref nextFireTick,"nextFireTick");Scribe_Values.Look(ref successfulRuns,"successfulRuns");Scribe_Values.Look(ref initialized,"initialized");Scribe_Values.Look(ref completed,"completed");}
 }
}