# Lilly Custom Storyteller — AI 작업 가이드

- PackageId: Lilly.CustomStoryteller
- AssemblyName: Lilly.CustomStoryteller
- RootNamespace: Lilly.CustomStoryteller
- 대상: RimWorld 1.7 / .NET SDK 10
- 저장소: https://github.com/RimWorldLilly/Lilly-Custom-Storyteller

## 파일
- Source/CustomStorytellerMod.cs: Mod Options UI, 프로필 관리, IncidentDef 선택 창
- Source/CustomStorytellerSettings.cs: 전역 일정, 커스텀 스토리텔러 프로필 및 컴포넌트 레이아웃 저장
- Source/CustomStorytellerDefManager.cs: 원본 StorytellerDef 복제, DefDatabase 등록/해제, 컴포넌트 구조 관리 및 필드 변경값 적용
- Source/StorytellerProfileEditor.cs: 복제 프로필의 기본/컴포넌트 설정 편집 UI와 컴포넌트 선택 창
- Source/CustomStorytellerGameComponent.cs: 세이브별 이벤트 진행 상태와 실행기
- Source/Mod.csproj: C# 프로젝트
- Build.bat: 로컬 Release 빌드
- .github/workflows/build.yml: SDK 10 CI 빌드

## 커스텀 스토리텔러 동작
- Mod Settings의 프로필을 불러와 원본 StorytellerDef를 복제한다.
- 복제본은 별도 defName으로 DefDatabase에 등록하며 원본 Def는 변경하지 않는다.
- StorytellerCompProperties의 추가/삭제/순서 변경은 componentLayout에 원본 컴포넌트 인덱스 또는 추가 컴포넌트 타입의 AssemblyQualifiedName으로 저장한다.
- 게임 시작 시 원본 컴포넌트 목록을 복제한 뒤 저장된 componentLayout을 적용하고 필드 변경값을 적용한다.
- 컴포넌트 구조가 바뀌면 comp:<index>:<field> 형식의 필드 변경 경로도 새 인덱스로 재배치한다.
- 런타임 컴포넌트 선택은 활성 어셈블리에서 public parameterless constructor와 유효한 StorytellerComp 컴포넌트 클래스를 가진 StorytellerCompProperties만 허용한다.
- 커스텀 프로필 삭제는 DefDatabase의 비공개 Remove 메서드를 사용한다. 현재 실행 중인 게임의 스토리텔러가 대상이면 삭제를 거부한다.
- 기존 세이브의 스토리텔러를 강제로 교체하지 않는다.

## 이벤트 스케줄러
- 등록된 IncidentDef를 검색 가능한 선택 창에서 지정하고 일정에 따라 실행한다.
- 첫 번째 플레이어 홈 맵을 대상으로 기본 IncidentParms를 생성하고 Storyteller.TryFire를 호출한다.
- 성공 시에만 반복 횟수를 증가시킨다.
- 일정 UI는 선택된 IncidentDef, 시작/주기/횟수, 최소 경과일/최소 정착민을 2행으로 표시한다.

## 제한 및 주의
- 범용 StorytellerCompProperties 필드 편집기는 기본 스칼라 필드만 지원한다.
- 복잡한 중첩 타입, 커스텀 코드 동작, 다른 모드 전용 필드는 별도 UI 또는 호환 처리가 필요할 수 있다.
- 컴포넌트 타입이 현재 로드된 모드에 존재하지 않으면 저장된 컴포넌트를 복원할 수 없으므로 경고 로그가 남고 해당 항목은 건너뛴다.
- DefDatabase에 동적 Def를 추가/제거하는 동작은 컴파일 성공만으로 게임 내 호환성이 보장되지 않으므로 새 게임 및 저장/로드 흐름에서 검증해야 한다.
- 공통 규칙은 RimWorldModBase README 및 작업별 SKILL.md를 따른다.
