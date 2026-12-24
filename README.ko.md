# Lilly Custom Storyteller

RimWorld 1.7용 커스텀 이벤트 스케줄러입니다.

## 구현된 기능
- 모드 옵션에서 IncidentDef defName으로 이벤트 등록
- 이벤트 활성화, 최초 시작 지연(게임 내 일수)
- 반복 주기 및 반복 횟수 설정 (0은 무제한)
- 정착 후 경과 일수와 살아있는 자유 정착민 최소 수 조건
- 성공 횟수와 다음 실행 시점의 세이브별 저장
- 실행 기록 초기화

## 사용법
모드 옵션에서 이벤트를 추가하고 IncidentDef의 defName(예: `RaidEnemy`)을 입력합니다. 시작 지연, 반복 주기, 반복 횟수, 최소 조건을 지정하고 활성화합니다. 대상은 첫 번째 플레이어 홈 맵이며, 원본 IncidentWorker의 실행 가능 검사를 통과해야 합니다.

## 제한
현재는 커스텀 IncidentDef 일정 실행의 초기 구현입니다. 기존 StorytellerDef 및 StorytellerCompProperties 전체의 범용 XML 편집, 임의 C# 속성 편집, 복합 조건 편집기, 확률 곡선, 프리셋 가져오기/내보내기는 미구현입니다. 게임 내 로드 및 기능 테스트는 별도 검증이 필요합니다.