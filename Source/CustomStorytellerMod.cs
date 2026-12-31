using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace Lilly.CustomStoryteller
{
    public sealed class CustomStorytellerMod : Mod
    {
        private readonly CustomStorytellerSettings settings;
        private Vector2 scroll;
        private string schedulerIntervalBuffer = string.Empty;

        public CustomStorytellerMod(ModContentPack content) : base(content)
        {
            settings = GetSettings<CustomStorytellerSettings>();
            schedulerIntervalBuffer = CustomStorytellerSettings.SchedulerCheckIntervalTicks.ToString(CultureInfo.InvariantCulture);
            CustomStorytellerDefManager.RegisterSavedProfiles();
        }

        public override string SettingsCategory() => "Lilly Custom Storyteller";

        public override void DoSettingsWindowContents(Rect rect)
        {
            float viewWidth = Mathf.Max(300f, rect.width - 20f);
            float viewHeight =
                32f + 46f + 38f +
                36f +
                CustomStorytellerSettings.Profiles.Count * 76f +
                12f + 30f + 46f + 38f +
                CustomStorytellerSettings.Schedules.Count * 118f +
                60f;

            Rect viewRect = new Rect(0f, 0f, viewWidth, viewHeight);
            Widgets.BeginScrollView(rect, ref scroll, viewRect);
            float y = 0f;

            Widgets.Label(new Rect(0f, y, viewWidth, 28f), "커스텀 스토리텔러 복제");
            y += 32f;
            Widgets.Label(new Rect(0f, y, viewWidth, 42f),
                "기존 스토리텔러를 복제해 별도의 선택 가능한 스토리텔러를 만듭니다. 원본 설정은 변경하지 않습니다.");
            y += 46f;

            if (Widgets.ButtonText(new Rect(0f, y, 180f, 30f), "기존 스토리텔러 복제"))
            {
                List<FloatMenuOption> options = new List<FloatMenuOption>();
                foreach (StorytellerDef source in DefDatabase<StorytellerDef>.AllDefsListForReading)
                {
                    if (CustomStorytellerDefManager.IsRegistered(source.defName))
                        continue;

                    StorytellerDef captured = source;
                    options.Add(new FloatMenuOption(
                        captured.LabelCap + " (" + captured.defName + ")",
                        delegate { AddClone(captured); }));
                }

                Find.WindowStack.Add(new FloatMenu(options));
            }

            y += 38f;

            for (int i = 0; i < CustomStorytellerSettings.Profiles.Count; i++)
            {
                CustomStorytellerProfile profile = CustomStorytellerSettings.Profiles[i];
                Rect row = new Rect(0f, y, viewWidth, 70f);
                Widgets.DrawMenuSection(row);
                Widgets.Label(new Rect(8f, y + 5f, viewWidth - 270f, 22f),
                    (profile.label ?? profile.customDefName) + "  ←  " + profile.sourceDefName);
                Widgets.Label(new Rect(8f, y + 29f, 150f, 22f), profile.customDefName);

                bool visible = profile.visible;
                Widgets.CheckboxLabeled(new Rect(165f, y + 29f, 105f, 22f), "선택창 표시", ref visible);
                if (visible != profile.visible)
                {
                    profile.visible = visible;
                    UpdateProfile(profile);
                }

                string newLabel = Widgets.TextField(
                    new Rect(280f, y + 29f, Mathf.Max(70f, viewWidth - 290f), 24f),
                    profile.label ?? string.Empty);
                if (newLabel != profile.label)
                {
                    profile.label = newLabel;
                    UpdateProfile(profile);
                }

                if (Widgets.ButtonText(new Rect(viewWidth - 260f, y + 5f, 78f, 24f), "설정 편집"))
                    Find.WindowStack.Add(new Dialog_StorytellerProfileEditor(profile, settings));

                if (Widgets.ButtonText(new Rect(viewWidth - 176f, y + 5f, 78f, 24f), "원본 정보"))
                {
                    StorytellerDef original = DefDatabase<StorytellerDef>.GetNamedSilentFail(profile.sourceDefName);
                    if (original != null)
                    {
                        Find.WindowStack.Add(new Dialog_MessageBox(
                            "원본: " + original.LabelCap +
                            "\nDef: " + original.defName +
                            "\n구성 요소: " + original.comps.Count));
                    }
                }

                if (Widgets.ButtonText(new Rect(viewWidth - 92f, y + 5f, 84f, 24f), "삭제"))
                {
                    CustomStorytellerProfile captured = profile;
                    string displayName = captured.label ?? captured.customDefName;
                    Find.WindowStack.Add(Dialog_MessageBox.CreateConfirmation(
                        "'" + displayName + "' 커스텀 스토리텔러를 삭제하시겠습니까?",
                        delegate { DeleteProfile(captured); }));
                }

                y += 76f;
            }

            y += 12f;
            Widgets.Label(new Rect(0f, y, viewWidth, 28f), "커스텀 이벤트 스케줄러");
            y += 30f;
            Widgets.Label(new Rect(0f, y, viewWidth, 42f),
                "이벤트를 목록에서 선택하고 실행 시점과 반복 조건을 설정합니다. 대상은 첫 번째 플레이어 정착지입니다.");
            y += 46f;

            float intervalLabelWidth = 190f;
            Widgets.Label(new Rect(0f, y, intervalLabelWidth, 24f), "스케줄 검사 간격 (틱)");
            Rect intervalInput = new Rect(intervalLabelWidth + 6f, y, 110f, 24f);
            if (string.IsNullOrEmpty(schedulerIntervalBuffer))
                schedulerIntervalBuffer = CustomStorytellerSettings.SchedulerCheckIntervalTicks.ToString(CultureInfo.InvariantCulture);
            int intervalValue = CustomStorytellerSettings.SchedulerCheckIntervalTicks;
            Widgets.TextFieldNumeric<int>(intervalInput, ref intervalValue, ref schedulerIntervalBuffer, 1, 60000);
            CustomStorytellerSettings.SchedulerCheckIntervalTicks = Mathf.Clamp(intervalValue, 1, 60000);
            if (Widgets.ButtonText(new Rect(intervalLabelWidth + 124f, y, 80f, 24f), "적용"))
            {
                settings.Write();
                Messages.Message("스케줄 검사 간격을 저장했습니다.", MessageTypeDefOf.PositiveEvent, false);
            }
            y += 36f;

            if (Widgets.ButtonText(new Rect(0f, y, 150f, 30f), "이벤트 추가"))
            {
                Find.WindowStack.Add(new Dialog_IncidentDefPicker(delegate(IncidentDef selected)
                {
                    IncidentScheduleSettings schedule =
                        new IncidentScheduleSettings(CustomStorytellerSettings.AllocateId());
                    schedule.incidentDefName = selected.defName;
                    CustomStorytellerSettings.Schedules.Add(schedule);
                    settings.Write();
                }));
            }

            if (Widgets.ButtonText(new Rect(160f, y, 150f, 30f), "실행 기록 초기화") && Current.Game != null)
                Current.Game.GetComponent<CustomStorytellerGameComponent>()?.ResetProgress();

            y += 38f;

            for (int i = 0; i < CustomStorytellerSettings.Schedules.Count; i++)
            {
                IncidentScheduleSettings schedule = CustomStorytellerSettings.Schedules[i];
                Rect row = new Rect(0f, y, viewWidth, 110f);
                Widgets.DrawMenuSection(row);

                bool enabled = schedule.enabled;
                Widgets.CheckboxLabeled(new Rect(8f, y + 5f, 90f, 24f), "활성화", ref enabled);
                if (enabled != schedule.enabled)
                {
                    schedule.enabled = enabled;
                    settings.Write();
                }

                IncidentDef selectedDef =
                    DefDatabase<IncidentDef>.GetNamedSilentFail(schedule.incidentDefName);
                string selectedLabel = selectedDef == null
                    ? "이벤트 선택"
                    : selectedDef.LabelCap.ToString();

                if (Widgets.ButtonText(new Rect(104f, y + 4f, Mathf.Max(120f, row.width - 204f), 26f), selectedLabel))
                {
                    IncidentScheduleSettings captured = schedule;
                    Find.WindowStack.Add(new Dialog_IncidentDefPicker(delegate(IncidentDef chosen)
                    {
                        captured.incidentDefName = chosen.defName;
                        settings.Write();
                    }));
                }

                if (Widgets.ButtonText(new Rect(row.width - 92f, y + 4f, 84f, 26f), "삭제"))
                {
                    CustomStorytellerSettings.Schedules.RemoveAt(i);
                    settings.Write();
                    break;
                }

                float innerWidth = row.width - 16f;
                float gap = 8f;
                float columnWidth = (innerWidth - gap * 2f) / 3f;
                DrawInt(new Rect(8f, y + 38f, columnWidth, 24f), "시작(일)",
                    schedule.startDays, delegate(int value) { schedule.startDays = value; settings.Write(); });
                DrawInt(new Rect(8f + columnWidth + gap, y + 38f, columnWidth, 24f), "주기(일)",
                    schedule.intervalDays, delegate(int value) { schedule.intervalDays = value; settings.Write(); }, 1);
                DrawInt(new Rect(8f + (columnWidth + gap) * 2f, y + 38f, columnWidth, 24f), "횟수(0=무한)",
                    schedule.repeatCount, delegate(int value) { schedule.repeatCount = value; settings.Write(); });

                float twoColumnWidth = (innerWidth - gap) / 2f;
                DrawInt(new Rect(8f, y + 72f, twoColumnWidth, 24f), "최소 경과일",
                    schedule.minDaysPassed, delegate(int value) { schedule.minDaysPassed = value; settings.Write(); });
                DrawInt(new Rect(8f + twoColumnWidth + gap, y + 72f, twoColumnWidth, 24f), "최소 정착민",
                    schedule.minColonists, delegate(int value) { schedule.minColonists = value; settings.Write(); });

                y += 118f;
            }

            Widgets.Label(new Rect(0f, y + 4f, viewWidth, 48f),
                "반복 횟수 0은 무제한입니다. 조건 미충족 또는 실행 불가 이벤트는 성공 횟수에 포함되지 않습니다.");
            Widgets.EndScrollView();
        }

        private void AddClone(StorytellerDef source)
        {
            string defName = CustomStorytellerSettings.AllocateProfileDefName(source.defName);
            CustomStorytellerProfile profile =
                new CustomStorytellerProfile(source.defName, defName, "Custom " + source.label);
            CustomStorytellerSettings.Profiles.Add(profile);

            if (!CustomStorytellerDefManager.Register(profile))
            {
                CustomStorytellerSettings.Profiles.Remove(profile);
                Messages.Message("스토리텔러 복제에 실패했습니다. 로그를 확인하세요.", MessageTypeDefOf.RejectInput, false);
                return;
            }

            settings.Write();
            Messages.Message("커스텀 스토리텔러를 추가했습니다. 새 게임의 스토리텔러 선택창에서 선택할 수 있습니다.",
                MessageTypeDefOf.PositiveEvent, false);
        }

        private void DeleteProfile(CustomStorytellerProfile profile)
        {
            if (profile == null)
                return;

            StorytellerDef currentDef = Current.Game != null ? Find.Storyteller?.def : null;
            if (currentDef != null && currentDef.defName == profile.customDefName)
            {
                Messages.Message("현재 게임에서 사용 중인 스토리텔러는 삭제할 수 없습니다.",
                    MessageTypeDefOf.RejectInput, false);
                return;
            }

            if (!CustomStorytellerDefManager.Unregister(profile))
            {
                Messages.Message("스토리텔러 등록 해제에 실패했습니다. 로그를 확인하세요.",
                    MessageTypeDefOf.RejectInput, false);
                return;
            }

            CustomStorytellerSettings.Profiles.Remove(profile);
            settings.Write();
            Messages.Message("커스텀 스토리텔러를 삭제했습니다.", MessageTypeDefOf.PositiveEvent, false);
        }

        private void UpdateProfile(CustomStorytellerProfile profile)
        {
            StorytellerDef def = DefDatabase<StorytellerDef>.GetNamedSilentFail(profile.customDefName);
            CustomStorytellerDefManager.ApplyProfileMetadata(def, profile);
            settings.Write();
        }

        private static void DrawInt(Rect rect, string label, int value, Action<int> onChanged, int minimum = 0)
        {
            float labelWidth = Mathf.Min(132f, Mathf.Max(76f, rect.width - 66f));
            Widgets.Label(new Rect(rect.x, rect.y, labelWidth, 24f), label);

            Rect inputRect = new Rect(rect.x + labelWidth + 4f, rect.y,
                Mathf.Max(48f, rect.width - labelWidth - 4f), 24f);
            string edited = Widgets.TextField(inputRect, value.ToString(CultureInfo.InvariantCulture));
            int parsed;
            if (int.TryParse(edited, NumberStyles.Integer, CultureInfo.InvariantCulture, out parsed) &&
                parsed >= minimum && parsed != value)
                onChanged(parsed);
        }
    }

    public sealed class Dialog_IncidentDefPicker : Window
    {
        private readonly Action<IncidentDef> onSelected;
        private Vector2 scroll;
        private string search = string.Empty;
        private string lastSearch;
        private readonly List<IncidentDef> allIncidents;
        private List<IncidentDef> filteredIncidents;

        public Dialog_IncidentDefPicker(Action<IncidentDef> onSelected)
        {
            this.onSelected = onSelected;
            allIncidents = DefDatabase<IncidentDef>.AllDefsListForReading
                .OrderBy(def => def.LabelCap.ToString(), StringComparer.OrdinalIgnoreCase)
                .ToList();
            filteredIncidents = allIncidents;
            doCloseX = true;
            closeOnClickedOutside = true;
            absorbInputAroundWindow = true;
        }

        public override Vector2 InitialSize => new Vector2(660f, 620f);

        public override void DoWindowContents(Rect inRect)
        {
            Widgets.Label(new Rect(0f, 0f, inRect.width, 28f), "이벤트 선택");
            search = Widgets.TextField(new Rect(0f, 30f, inRect.width, 28f), search ?? string.Empty);

            if (lastSearch != search)
            {
                lastSearch = search;
                filteredIncidents = string.IsNullOrEmpty(search)
                    ? allIncidents
                    : allIncidents.FindAll(def =>
                        def.LabelCap.ToString().IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        (def.label ?? string.Empty).IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        def.defName.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        (def.modContentPack != null &&
                         def.modContentPack.Name.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0));
            }

            Rect outRect = new Rect(0f, 64f, inRect.width, inRect.height - 64f);
            float rowHeight = 34f;
            Rect viewRect = new Rect(0f, 0f, outRect.width - 18f,
                Mathf.Max(outRect.height, filteredIncidents.Count * rowHeight));

            Widgets.BeginScrollView(outRect, ref scroll, viewRect);
            if (filteredIncidents.Count == 0)
            {
                Widgets.Label(new Rect(8f, 8f, viewRect.width - 16f, 28f), "검색 결과가 없습니다.");
            }
            else
            {
                for (int i = 0; i < filteredIncidents.Count; i++)
                {
                    IncidentDef incident = filteredIncidents[i];
                    Rect row = new Rect(0f, i * rowHeight, viewRect.width, rowHeight - 2f);
                    string label = string.IsNullOrEmpty(incident.label)
                        ? incident.defName
                        : incident.LabelCap.ToString();

                    if (Widgets.ButtonText(new Rect(row.x, row.y, row.width - 150f, row.height), label))
                    {
                        onSelected?.Invoke(incident);
                        Close();
                        break;
                    }

                    Widgets.Label(new Rect(row.x + row.width - 146f, row.y + 5f, 142f, 22f),
                        incident.defName);
                }
            }

            Widgets.EndScrollView();
        }
    }
}