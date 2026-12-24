# Lilly-Custom-Storyteller 개발 계획

| 항목 | 값 |
|---|---|
| 상태 | [~] 초기 스케줄러 구현 완료, 게임 내 검증 대기 |
| 최종 갱신일 | 2026-12-24 |
| PackageId | Lilly.CustomStoryteller |
| 기본 브랜치 | main |
| 대상 | RimWorld 1.7 / .NET SDK 10 |

## 요구사항
| ID | 내용 | 상태 |
|---|---|---|
| R01 | IncidentDef 일정 등록·활성화 | [~] |
| R02 | 시작 지연(게임 내 일수) | [~] |
| R03 | 반복 주기·횟수, 0은 무제한 | [~] |
| R04 | 최소 정착 경과 일수 | [~] |
| R05 | 최소 자유 정착민 수 | [~] |
| R06 | 실행 횟수·다음 실행 시점 세이브 저장 | [~] |
| R07 | 실행 진행 초기화 | [~] |
| R08 | StorytellerCompProperties 범용 편집 | [ ] |
| R09 | 복합 조건 빌더 | [ ] |
| R10 | 확률 곡선·MTB | [ ] |
| R11 | 프리셋 | [ ] |
| R12 | 타 모드 XML/C# 필드 편집 | [ ] |

## 기술 조사
RimWorldLib의 1.7 소스에서 StorytellerDef.comps, StorytellerCompProperties, Storyteller.TryFire, FiringIncident, StorytellerUtility.DefaultParmsNow 및 IncidentWorker 실행 검사를 확인했다. GameComponent는 Game 인자를 전달해 생성되므로 Game(Game) 생성자를 구현했다.

## 구현
- ModSettings: 글로벌 IncidentDef 일정.
- GameComponent: 세이브별 실행 상태.
- UI: Def 이름, 활성화, 시작 지연, 주기, 반복 횟수, 최소 경과 일수·정착민 수.
- 실행: 기본 IncidentParms + Storyteller.TryFire.
- 대상: 첫 번째 플레이어 홈 맵.

## 빌드 및 테스트
| ID | 항목 | 결과 |
|---|---|---|
| V01 | GitHub Actions Windows / .NET SDK 10 Release 빌드 | 성공 |
| V02 | Assemblies/Lilly.CustomStoryteller.dll 생성 | 성공 |
| V03 | 생성 DLL 저장소 반영 | 성공 |
| V04 | RimWorld 1.7 게임 로드 및 모드 옵션 UI | 미실행 |
| V05 | 새 게임·저장/로드·반복 상태 | 미실행 |
| V06 | 실제 IncidentDef 실행 | 미실행 |
| V07 | DLC 및 타 모드 Def 호환성 | 미실행 |

## 제한
현재는 커스텀 IncidentDef 일정 실행의 초기 구현이다. 기존 StorytellerDef/StorytellerCompProperties 전체 편집, 복합 조건, 확률 곡선, 프리셋 및 타 모드 C# 동작 편집은 미구현이다. 게임 내 테스트는 수행하지 않았다.

## 다음 단계
1. RimWorld 1.7에서 실제 모드 로드 및 옵션 UI 확인.
2. 저장·로드 후 실행 횟수와 다음 실행 시점 유지 확인.
3. StorytellerCompProperties 필드 메타데이터 탐색·편집기 구현.
4. 조건 빌더, 프리셋, 확률/MTB 지원.
