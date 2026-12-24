# Lilly Custom Storyteller — AI 작업 가이드

- PackageId: `Lilly.CustomStoryteller`
- AssemblyName: `Lilly.CustomStoryteller`
- RootNamespace: `Lilly.CustomStoryteller`
- 대상: RimWorld 1.7 / .NET SDK 10
- 저장소: https://github.com/RimWorldLilly/Lilly-Custom-Storyteller

## 파일
- `Source/CustomStorytellerMod.cs`: Mod Options UI
- `Source/CustomStorytellerSettings.cs`: 전역 일정 설정
- `Source/CustomStorytellerGameComponent.cs`: 세이브별 진행 상태와 실행기
- `Source/Mod.csproj`: C# 프로젝트
- `Build.bat`: 로컬 Release 빌드
- `.github/workflows/build.yml`: SDK 10 CI 빌드

## 동작
등록된 IncidentDef를 일정에 따라 실행한다. 첫 번째 플레이어 홈 맵을 대상으로 기본 IncidentParms를 생성하고 Storyteller.TryFire를 호출한다. 성공 시에만 반복 횟수를 증가시킨다. 설정은 ModSettings, 실행 상태는 GameComponent에 저장한다.

현재는 시작 지연, 반복 주기·횟수, 최소 정착 경과 일수, 최소 자유 정착민 수만 구현했다. 범용 StorytellerCompProperties 편집, 조건 빌더, 프리셋 및 임의 C# 동작 편집은 미구현이다.

공통 규칙은 메인 README의 RimWorldModBase 지침과 작업별 SKILL.md를 따른다.