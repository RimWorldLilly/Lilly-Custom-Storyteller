# Lilly-Custom-Storyteller 개발 계획

| 항목 | 값 |
|---|---|
| 상태 | [~] 기존 스토리텔러 복제 기반 구현, 범용 설정 편집기 및 게임 내 검증 대기 |
| 최종 갱신일 | 2026-12-24 |
| PackageId | Lilly.CustomStoryteller |
| 기본 브랜치 | main |
| 대상 | RimWorld 1.7 / .NET SDK 10 |

## 확정 설계
기존 StorytellerDef를 원본으로 선택해 별도의 커스텀 StorytellerDef를 생성한다. 원본 Def는 수정하지 않는다. 복제본은 새 게임의 스토리텔러 선택창에서 선택하며, 기존 저장 게임을 자동으로 교체하지 않는다.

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
| R08 | 기존 StorytellerDef 복제 및 별도 등록 | [~] |
| R09 | 복제 프로필 저장 및 새 게임 선택창 노출 | [~] |
| R10 | StorytellerCompProperties 범용 필드 편집 | [ ] |
| R11 | 복합 조건 빌더 및 확률/MTB 편집 | [ ] |
| R12 | 프리셋 가져오기·내보내기 | [ ] |
| R13 | 타 모드 전용 필드 및 C# 동작 호환 | [ ] |

## 기술 조사
RimWorld 1.7의 Storyteller 생성자는 StorytellerDef의 comps를 순회해 compClass 인스턴스를 생성하고 각 Properties를 연결한다. Storyteller 선택 UI는 DefDatabase<StorytellerDef>.AllDefs를 순회한다. 따라서 복제본을 DefDatabase에 별도 등록하면 새 게임 선택 UI에 노출할 수 있다. DefDatabase.Add는 중복 이름을 자동 변경하므로 프로필 defName은 충돌하지 않게 생성한다.

StorytellerDef는 comp 목록, 적응/위협 곡선, 표시 메타데이터를 보유한다. 컴포넌트 Properties에는 Def 참조, 타입, 목록 및 커스텀 필드가 포함될 수 있다. 복제 시 원본과 공유하면 안 되는 변경 가능한 객체 그래프는 분리하고 Def/Type/Unity 참조는 공유한다.

## 구현
- ModSettings에 원본 Def 이름, 복제 Def 이름, 표시명 및 노출 여부를 저장.
- 게임 시작 시 저장된 프로필을 복제해 DefDatabase에 등록.
- 새 프로필 생성 시 기존 StorytellerDef를 선택하고 별도 Def를 추가.
- 복제본의 표시명 및 선택창 노출 여부 편집.
- 기존 IncidentDef 일정 실행 기능 유지.

## 빌드 및 테스트
| 항목 | 결과 |
|---|---|
| SDK 10 Release CI 빌드 | 이번 변경 CI 대기 |
| 복제 Def 생성 및 등록 | 게임 내 미검증 |
| 새 게임 스토리텔러 선택창 | 게임 내 미검증 |
| 원본 Def와 복제본의 설정 객체 분리 | 게임 내 미검증 |
| 저장·로드 후 복제 프로필 재등록 | 게임 내 미검증 |
| 기존 IncidentDef 스케줄러 | 이전 CI 컴파일 성공, 게임 내 미검증 |

## 다음 단계
1. 복제본의 StorytellerCompProperties 목록 및 필드 탐색 UI.
2. 숫자, bool, enum, 문자열, Def 참조 및 리스트 편집 지원.
3. SimpleCurve 및 중첩 XML 객체 편집기.
4. 조건 빌더, 확률/MTB 설정, 프리셋.
5. 실제 RimWorld 1.7 새 게임 생성, 저장/로드 및 DLC/타 모드 조합 검증.
