using RimWorld;
using UnityEngine;
using Verse;
namespace Lilly.CustomStoryteller
{
 public sealed class CustomStorytellerMod : Mod
 {
  private readonly CustomStorytellerSettings settings; private Vector2 scroll;
  public CustomStorytellerMod(ModContentPack content):base(content){settings=GetSettings<CustomStorytellerSettings>();}
  public override string SettingsCategory()=>"Lilly Custom Storyteller";
  public override void DoSettingsWindowContents(Rect rect)
  {
   Rect view=new Rect(0,0,rect.width-20,CustomStorytellerSettings.Schedules.Count*116f+190f);
   Widgets.BeginScrollView(rect,ref scroll,view); float y=0;
   Widgets.Label(new Rect(0,y,view.width,28),"커스텀 이벤트 스케줄러"); y+=30;
   Widgets.Label(new Rect(0,y,view.width,42),"IncidentDef를 지정한 시점과 반복 주기에 실행합니다. 대상은 첫 번째 플레이어 정착지입니다."); y+=46;
   if(Widgets.ButtonText(new Rect(0,y,150,30),"이벤트 추가")){CustomStorytellerSettings.Schedules.Add(new IncidentScheduleSettings(CustomStorytellerSettings.AllocateId()));settings.Write();}
   if(Widgets.ButtonText(new Rect(160,y,150,30),"실행 기록 초기화")&&Current.Game!=null)Current.Game.GetComponent<CustomStorytellerGameComponent>()?.ResetProgress();
   y+=38;
   for(int i=0;i<CustomStorytellerSettings.Schedules.Count;i++){
    IncidentScheduleSettings s=CustomStorytellerSettings.Schedules[i]; Rect r=new Rect(0,y,view.width,108); Widgets.DrawMenuSection(r);
    Widgets.CheckboxLabeled(new Rect(8,y+5,90,24),"활성화",ref s.enabled);
    Widgets.Label(new Rect(104,y+5,76,24),"IncidentDef");
    s.incidentDefName=Widgets.TextField(new Rect(180,y+5,190,24),s.incidentDefName??"");
    IncidentDef d=DefDatabase<IncidentDef>.GetNamedSilentFail(s.incidentDefName);
    Widgets.Label(new Rect(378,y+5,r.width-386,24),d==null?"Def를 찾을 수 없음":d.label);
    float x=8; DrawInt(ref s.startDays,"시작(일)",ref x,y+38);
    DrawInt(ref s.intervalDays,"주기(일)",ref x,y+38);
    DrawInt(ref s.repeatCount,"횟수(0=무한)",ref x,y+38);
    DrawInt(ref s.minDaysPassed,"최소 경과일",ref x,y+68);
    DrawInt(ref s.minColonists,"최소 정착민",ref x,y+68);
    if(Widgets.ButtonText(new Rect(r.width-92,y+72,84,26),"삭제")){CustomStorytellerSettings.Schedules.RemoveAt(i);settings.Write();break;}
    y+=114;
   }
   Widgets.Label(new Rect(0,y+4,view.width,48),"반복 횟수 0은 무제한입니다. 조건 미충족 또는 실행 불가 이벤트는 성공 횟수에 포함되지 않습니다.");
   Widgets.EndScrollView();
  }
  private static void DrawInt(ref int value,string label,ref float x,float y)
  {Widgets.Label(new Rect(x,y,78,24),label);x+=78;string b=value.ToString();b=Widgets.TextField(new Rect(x,y,48,24),b);if(int.TryParse(b,out int n))value=n;x+=132;}
 }
}