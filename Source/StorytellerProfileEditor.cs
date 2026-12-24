using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using RimWorld;
using UnityEngine;
using Verse;

namespace Lilly.CustomStoryteller
{
 public sealed class Dialog_StorytellerProfileEditor:Window
 {
  private readonly CustomStorytellerProfile profile;
  private readonly CustomStorytellerSettings settings;
  private Vector2 scroll;
  private readonly Dictionary<string,string> drafts=new Dictionary<string,string>();
  private static readonly BindingFlags Flags=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.DeclaredOnly;
  public Dialog_StorytellerProfileEditor(CustomStorytellerProfile profile,CustomStorytellerSettings settings)
  {this.profile=profile;this.settings=settings;doCloseButton=true;doCloseX=true;absorbInputAroundWindow=true;closeOnClickedOutside=false;}
  public override Vector2 InitialSize=>new Vector2(900f,720f);
  public override void DoWindowContents(Rect inRect)
  {
   StorytellerDef def=DefDatabase<StorytellerDef>.GetNamedSilentFail(profile.customDefName);
   if(def==null){Widgets.Label(inRect,"복제된 StorytellerDef를 찾을 수 없습니다.");return;}
   Rect header=new Rect(0,0,inRect.width,48);
   Widgets.Label(new Rect(header.x,header.y,header.width,24),"스토리텔러 설정 편집: "+profile.label);
   Widgets.Label(new Rect(header.x,header.y+23,header.width,22),"원본: "+profile.sourceDefName+"   /   수정값은 프로필에 저장되며 게임 시작 시 다시 적용됩니다.");
   Rect outRect=new Rect(0,52,inRect.width,inRect.height-88);
   float contentHeight=GetContentHeight(def);
   Rect viewRect=new Rect(0,0,outRect.width-18,contentHeight);
   Widgets.BeginScrollView(outRect,ref scroll,viewRect);
   float y=0;
   DrawSection(viewRect.width,ref y,"스토리텔러 기본 설정");
   DrawFields(def,typeof(StorytellerDef),"def:",viewRect.width,ref y);
   for(int i=0;i<def.comps.Count;i++)
   {
    StorytellerCompProperties comp=def.comps[i];
    DrawSection(viewRect.width,ref y,"컴포넌트 "+(i+1)+" — "+comp.GetType().Name);
    DrawFields(comp,comp.GetType(),"comp:"+i+":",viewRect.width,ref y);
   }
   Widgets.EndScrollView();
   Widgets.Label(new Rect(0,inRect.height-30,inRect.width,24),"지원: bool / 정수 / 실수 / 문자열 / enum / Def 참조. 리스트·곡선·중첩 객체는 다음 편집기 단계에서 지원합니다.");
  }
  private float GetContentHeight(StorytellerDef def)
  {
   float h=80f+CountEditable(typeof(StorytellerDef))*34f;
   foreach(var comp in def.comps)h+=46f+CountEditable(comp.GetType())*34f;
   return Math.Max(h,180f);
  }
  private int CountEditable(Type type)
  {
   int count=0;
   for(Type current=type;current!=null&&current!=typeof(object)&&current!=typeof(Def);current=current.BaseType)
    foreach(FieldInfo f in current.GetFields(Flags))if(IsEditable(f))count++;
   return count;
  }
  private void DrawSection(float width,ref float y,string title)
  {Rect r=new Rect(0,y,width,28);Widgets.DrawMenuSection(r);Widgets.Label(new Rect(8,y+4,width-16,22),title);y+=32;}
  private void DrawFields(object target,Type type,string prefix,float width,ref float y)
  {
   for(Type current=type;current!=null&&current!=typeof(object)&&current!=typeof(Def);current=current.BaseType)
   {
    FieldInfo[] fields=current.GetFields(Flags);
    Array.Sort(fields,(a,b)=>string.Compare(a.Name,b.Name,StringComparison.Ordinal));
    foreach(FieldInfo field in fields)
    {
     if(!IsEditable(field))continue;
     string path=prefix+field.Name;
     object raw=field.GetValue(target);
     string value=Format(raw,field.FieldType);
     if(!drafts.ContainsKey(path))drafts[path]=value;
     string shown=drafts[path];
     Rect row=new Rect(4,y,width-8,30);
     Widgets.Label(new Rect(row.x,row.y+3,260,24),field.Name);
     if(field.FieldType==typeof(bool))
     {
      bool b=raw!=null&&(bool)raw;
      Widgets.CheckboxLabeled(new Rect(row.x+270,row.y+2,180,24),"활성",ref b);
      if(raw==null||b!=(bool)raw)Save(path,b.ToString());
     }
     else if(field.FieldType.IsEnum)
     {
      if(Widgets.ButtonText(new Rect(row.x+270,row.y+2,260,24),value))
      {
       List<FloatMenuOption> opts=new List<FloatMenuOption>();
       foreach(object option in Enum.GetValues(field.FieldType))
       {string selected=option.ToString();opts.Add(new FloatMenuOption(selected,delegate(){Save(path,selected);}));}
       Find.WindowStack.Add(new FloatMenu(opts));
      }
     }
     else
     {
      string edited=Widgets.TextField(new Rect(row.x+270,row.y+2,Mathf.Min(360f,width-550f),24),shown);
      if(edited!=shown)
      {
       drafts[path]=edited;
       if(IsValid(field.FieldType,edited))Save(path,edited);
      }
      if(typeof(Def).IsAssignableFrom(field.FieldType))
       Widgets.Label(new Rect(row.x+640,row.y+3,width-650,22),"Def 이름 입력");
     }
     y+=34;
    }
   }
  }
  private bool IsEditable(FieldInfo f)
  {
   Type t=f.FieldType;
   if(f.IsStatic||f.IsInitOnly||f.IsNotSerialized||Attribute.IsDefined(f,typeof(UnsavedAttribute),true))return false;
   if(f.Name=="compClass")return false;
   return t==typeof(bool)||t==typeof(int)||t==typeof(float)||t==typeof(double)||t==typeof(long)||t==typeof(string)||t.IsEnum||typeof(Def).IsAssignableFrom(t);
  }
  private string Format(object value,Type type)
  {
   if(value==null)return "";
   if(value is IFormattable)return ((IFormattable)value).ToString(null,CultureInfo.InvariantCulture);
   return value.ToString();
  }
  private bool IsValid(Type type,string value)
  {
   if(type==typeof(string))return true;
   if(typeof(Def).IsAssignableFrom(type))
   {
    if(string.IsNullOrEmpty(value))return true;
    MethodInfo method=typeof(DefDatabase<>).MakeGenericType(type).GetMethod("GetNamedSilentFail",BindingFlags.Public|BindingFlags.Static,null,new Type[]{typeof(string)},null);
    return method!=null&&method.Invoke(null,new object[]{value})!=null;
   }
   if(type.IsEnum){try{Enum.Parse(type,value,true);return true;}catch{return false;}}
   if(type==typeof(int)){int n;return int.TryParse(value,NumberStyles.Integer,CultureInfo.InvariantCulture,out n);}
   if(type==typeof(long)){long n;return long.TryParse(value,NumberStyles.Integer,CultureInfo.InvariantCulture,out n);}
   if(type==typeof(float)){float n;return float.TryParse(value,NumberStyles.Float,CultureInfo.InvariantCulture,out n);}
   if(type==typeof(double)){double n;return double.TryParse(value,NumberStyles.Float,CultureInfo.InvariantCulture,out n);}
   return type==typeof(bool);
  }
  private void Save(string path,string value)
  {CustomStorytellerDefManager.SaveFieldOverride(profile,path,value);settings.Write();}
 }
}
