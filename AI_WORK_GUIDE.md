# Lilly Custom Storyteller — AI 작업 가이드

먼저 [README.md](README.md), [공통 지침](https://github.com/RimWorldLilly/RimWorldModBase/blob/master/README.MD), [plan.md](plan.md)를 읽는다.

- 대상: RimWorld 1.7. 현재 저장소는 문서만 존재한다.
- 목표: 모드 옵션에서 스토리텔러와 이벤트를 최대한 편집한다.
- XML 필드 자동 노출과 실제 실행 기능을 구분한다. Def 복제만으로 C#에 고정된 동작이 변경된다고 가정하지 않는다.
- 기존 스토리텔러 유지와 커스텀 스케줄러를 분리하고 중복 실행을 방지한다.
- 게임별 반복 횟수와 마지막 실행 시점은 세이브에 저장하고 프리셋은 모드 설정에 저장하는 방향으로 검토한다.
- 실제 1.7 API 및 DLL을 확인하기 전 패치 대상과 시그니처를 확정하지 않는다.
- 코드·빌드·게임 테스트는 아직 수행하지 않았다. 진행 상태는 plan.md에 기록한다.
