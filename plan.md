# Lilly-Custom-Storyteller 개발 계획

| 항목 | 값 |
|---|---|
| 상태 | [~] 초기 스케줄러 구현 및 빌드 수정 |
| 최종 갱신일 | 2026-12-24 |
| PackageId | Lilly.CustomStoryteller |
| 기본 브랜치 | main |
| 대상 | RimWorld 1.7 / .NET SDK 10 |

## 요구사항 및 상태
| ID | 내용 | 상태 |
|---|---|---|
| R01 | IncidentDef 일정 등록·활성화 | [~] |
| R02 | 시작 지연(게임 내 일수) | [~] |
| R03 | 반복 주기·횟수, 0은 무제한 | [~] |
| R04 | 최소 정착 경과 일수 조건 | [~] |
| R05 | 최소 자유 정착민 수 조건 | [~] |
| R06 | 실행 횟수·다음 실행 시점 세이브 저장 | [~] |
| R07 | 실행 진행 초기화 | [~] |
| R08 | StorytellerCompProperties 범용 편집 | [ ] |
| R09 | 복합 조건 빌더 | [ ] |
| R10 | 확률 곡선·MTB | [ ] |
| R11 | 프리셋 생성·가져오기·내보내기 | [ ] |
| R12 | 타 모드 XML/C# 필드 편집 | [ ] |

## 현재 구현
ModSettings 일정 목록과 GameComponent 세이브별 진행 상태를 분리했다. IncidentDef 이름을 지정해 기본 IncidentParms를 생성하고 Storyteller.TryFire 경로로 실행한다. 성공 실행만 반복 횟수에 포함한다. 대상은 첫 번째 플레이어 홈 맵이다.

## 빌드 및 테스트
| ID | 항목 | 결과 |
|---|---|---|
| V01 | GitHub Actions SDK 10 Release 빌드 | [!] 첫 실행 컴파일 실패: GameComponent 생성자, Math using, IncidentDef using |
| V02 | 오류 수정 후 재빌드 | [~] 수정 커밋 후 실행 대기 |
| V03 | DLL 생성 및 저장소 반영 | [ ] |
| V04 | RimWorld 1.7 로드 및 UI | [ ] |
| V05 | 저장/로드 및 반복 상태 | [ ] |
| V06 | 실제 IncidentDef 실행 | [ ] |

## 위험 및 제한
- 현재는 커스텀 IncidentDef 일정 실행의 초기 구현이다. 기존 StorytellerDef/StorytellerCompProperties 전체 편집은 미구현.
- 임의 모드 C# 컴포넌트 동작은 필드 편집만으로 재작성할 수 없다.
- 맵이 없거나 IncidentWorker가 실행을 거부하면 실행 횟수는 증가하지 않고 재검사한다.
- 일정 정의는 ModSettings 전역 설정, 실행 상태는 세이브별이다.
- 게임 내 로드 및 기능 검증은 수행하지 않았다.

## 다음 작업
1. CI 컴파일 오류 수정 확인 및 DLL 생성.
2. StorytellerDef/StorytellerCompProperties의 필드 메타데이터 탐색·편집기.
3. 조건 빌더, 프리셋, 확률/MTB 지원.
4. 게임 내 테스트.
