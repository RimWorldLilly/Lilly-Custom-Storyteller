# Lilly Custom Storyteller — AI 작업 가이드

- PackageId: Lilly.CustomStoryteller
- AssemblyName: Lilly.CustomStoryteller
- RootNamespace: Lilly.CustomStoryteller
- 대상: RimWorld 1.7 / .NET SDK 10
- 저장소: https://github.com/RimWorldLilly/Lilly-Custom-Storyteller

## 파일
- Source/CustomStorytellerMod.cs: Mod Options UI 및 복제 프로필 생성
- Source/CustomStorytellerSettings.cs: 전역 일정 및 커스텀 스토리텔러 프로필
- Source/CustomStorytellerDefManager.cs: 원본 StorytellerDef 복제, DefDatabase 등록 및 필드 변경값 적용
- Source/StorytellerProfileEditor.cs: 복제 프로필의 기본/컴포넌트 설정 편집 UI
- Source/CustomStorytellerGameComponent.cs: 세이브별 이벤트 진행 상태와 실행기
- Source/Mod.csproj: C# 프로젝트
- Build.bat: 로컬 Release 빌드
- .github/workflows/build.yml: SDK 10 CI 빌드

## 커스텀 스토리텔러 동작
- Mod Settings의 프로필을 불러와 원본 StorytellerDef를 복제한다.
- 복제본은 별도 defName으로 DefDatabase에 등록하며 원본 Def는 변경하지 않는다.
- StorytellerCompProperties를 포함한 변경 가능한 객체 그래프는 깊은 복제를 시도하고 Def, Type, Unity 객체 등 공유해야 하는 참조는 유지한다.
- 복제본은 기본적으로 스토리텔러 선택창에 표시된다.
- 기존 세이브의 스토리텔러를 강제로 교체하지 않는다.

## 이벤트 스케줄러
등록된 IncidentDef를 일정에 따라 실행한다. 첫 번째 플레이어 홈 맵을 대상으로 기본 IncidentParms를 생성하고 Storyteller.TryFire를 호출한다. 성공 시에만 반복 횟수를 증가시킨다.

## 제한 및 주의
- 범용 StorytellerCompProperties 필드 편집기는 아직 미구현이다.
- 복잡한 중첩 타입, 커스텀 코드 동작, 다른 모드 전용 필드는 별도 UI 또는 호환 처리가 필요할 수 있다.
- DefDatabase에 동적 Def를 추가하는 동작은 컴파일 성공만으로 게임 내 호환성이 보장되지 않으므로 새 게임 시작 흐름에서 검증해야 한다.
- 공통 규칙은 RimWorldModBase README 및 작업별 SKILL.md를 따른다.
