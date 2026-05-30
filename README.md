# dotnet-developer — ASP.NET Core & .NET Aspire 전문가 학습 워크스페이스

ASP.NET Core C# 서버 개발자가 **ASP.NET Core**와 **.NET Aspire** 전문가 레벨에 도달하기 위한 학습 기록 저장소입니다.
코드 실습과 공부 노트를 한곳에 모아 추적합니다.

- 멘토 에이전트: `aspnet-aspire-mentor` (Claude Code custom agent)
- 가르치고 시키는 역할은 멘토가, 코드를 직접 짜야 할 때는 `dotnet-api-developer` 에이전트가 담당합니다.
- 원격: `git@github.com:SejuneOh/dotnet-developer.git`

## 사용 방법

1. **학습 시작 / 다음 단계 질문** → 멘토 에이전트에게: "다음 뭐 공부하지?", "X 가르쳐줘", "왜 X 야?"
2. **실습 코드**는 해당 단계 폴더(`01-csharp-mastery/` 등) 아래에 작성합니다.
3. **핵심 정리**는 각 폴더의 `NOTES.md`에, 자유 메모/ADR/치트시트는 `notes/`에 둡니다.
4. 세션마다 [`PROGRESS.md`](./PROGRESS.md)에 진도가 기록되고, [`CURRICULUM.md`](./CURRICULUM.md)의 체크박스가 갱신됩니다.
5. 작고 자주 커밋합니다 (git 연습도 겸함). conventional-commit 스타일 권장:
   - `feat(03-internals): build custom middleware pipeline exercise`
   - `docs(notes): add DI lifetimes cheatsheet`

## 구조

```
00-calibration/            진단 & 베이스라인
01-csharp-mastery/         모던 C# 언어 심화
02-async-concurrency/      비동기 / 동시성 / 성능
03-aspnetcore-internals/   ASP.NET Core 내부 동작 (핵심)
04-data-access/            EF Core / Dapper / 캐싱
05-api-security-realtime/  API 설계 / 보안 / gRPC / SignalR
06-testing-quality/        테스트 & 품질
07-architecture/           아키텍처 & 설계 (Clean/DDD/CQRS/VSA)
08-distributed-systems/    분산 시스템 기초 & 회복탄력성
09-dotnet-aspire/          .NET Aspire (오케스트레이션/통합/관측성)
10-observability-production/ OpenTelemetry / 컨테이너 / CI-CD / 운영
11-capstone/               종합 캡스톤 프로젝트
notes/                     자유 메모, ADR, 치트시트
```

## 학습 원칙

- **왜(why)를 이해한다.** 동작 방식뿐 아니라 내부 구현과 트레이드오프까지.
- **손으로 한다.** 모든 개념은 직접 작성해 커밋한 코드로 마무리한다.
- **공식 문서로 검증한다.** Microsoft Learn 기준, 대상 .NET 버전을 명시한다 (기본: 최신 LTS).
