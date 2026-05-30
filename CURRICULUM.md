# 전문가 커리큘럼 — ASP.NET Core & .NET Aspire

대상 .NET 버전: **최신 LTS / .NET 9 기준** (모듈별로 멘토가 버전을 검증).
각 모듈을 완료하면 체크박스를 채웁니다. 깊이 우선 — 동작 + 내부 구현 + 트레이드오프.

## Phase 0 — Calibration & Baseline
- [ ] 현재 레벨 진단 (C#, async, 내부동작, 데이터, 테스트, 아키텍처, 분산, Aspire)
- [ ] 목표/기간 설정, 베이스라인 프로젝트 생성, "전문가"의 정의 합의

## Phase 1 — Modern C# Language Mastery
- [ ] 값/참조 의미론, struct/record/record struct, in/ref/out, ref struct
- [ ] Span<T> / Memory<T> / stackalloc
- [ ] Nullable reference types, 패턴 매칭(list/property), switch expression
- [ ] 제네릭 심화: variance, 제약, generic math (INumber<T>)
- [ ] 델리게이트/표현식 트리/클로저와 할당 비용
- [ ] IDisposable/IAsyncDisposable, using 의미, finalizer, SafeHandle
- [ ] LINQ 내부: 지연 실행, iterator 상태머신, 할당 프로파일
- [ ] Source generator / analyzer 소비 + 간단 작성
- [ ] 동등성, GetHashCode, comparer, 불변성 패턴

## Phase 2 — Async, Concurrency & Performance
- [ ] Task/ValueTask, async 상태머신, ConfigureAwait, ASP.NET Core에 sync context가 없는 이유
- [ ] IAsyncEnumerable, Channels, Parallel, TPL Dataflow
- [ ] CancellationToken 엔드투엔드, 타임아웃
- [ ] 스레드풀, starvation, sync-over-async 데드락, lock/SemaphoreSlim/Interlocked
- [ ] 메모리: GC 세대, LOH, ArrayPool<T>, ObjectPool, 박싱
- [ ] BenchmarkDotNet, dotnet-trace/-counters/-gcdump

## Phase 3 — ASP.NET Core Internals (핵심)
- [ ] Generic Host & WebApplication 부팅, IHostedService/BackgroundService, graceful shutdown
- [ ] 미들웨어 파이프라인 직접 구현, RequestDelegate, short-circuit, 순서, custom middleware
- [ ] DI 내부: 라이프타임, captive dependency, scope validation, keyed services, IOptions*
- [ ] Configuration 시스템: provider, 우선순위, reload, binding, secrets
- [ ] Minimal API vs MVC: 라우팅, 엔드포인트 메타데이터, IEndpointFilter, model binding, TypedResults
- [ ] Kestrel 내부: 커넥션, HTTP/1.1·2·3, limits/timeouts
- [ ] 예외 처리(IExceptionHandler, ProblemDetails), 필터/검증
- [ ] 로깅: ILogger, 구조적 로깅, 스코프, source-generated logging

## Phase 4 — Data Access Mastery
- [ ] EF Core 심화: change tracking, 쿼리 파이프라인, compiled query, AsNoTracking, split query, DbContext pooling, interceptor
- [ ] N+1 탐지, 쿼리플랜, 인덱싱, DTO projection
- [ ] 마이그레이션 팀 전략, 무중단 스키마 변경
- [ ] Dapper / raw SQL로 내려가는 기준
- [ ] 캐싱: IMemoryCache, HybridCache, 분산캐시(Redis), 무효화, stampede 방지
- [ ] Outbox 패턴, 멱등성, 낙관/비관 동시성

## Phase 5 — API Design, Security & Real-Time
- [ ] REST 성숙도, 버저닝, 페이징/필터/정렬 계약, ProblemDetails(RFC 7807/9457)
- [ ] OpenAPI(.NET 내장), 클라이언트 생성
- [ ] AuthN/AuthZ 심화: cookie/JWT/OAuth2/OIDC, 정책/클레임/역할, authorization handler, resource-based
- [ ] Identity, 토큰 검증 내부, refresh token, 키 로테이션
- [ ] Data Protection, CORS, antiforgery, rate limiting, 보안 헤더, HTTPS/HSTS
- [ ] gRPC(스트리밍) & SignalR(허브, scale-out backplane) — 선택 기준

## Phase 6 — Testing & Quality
- [ ] xUnit 단위 테스트, Moq/NSubstitute, 테스트 설계, fake vs mock
- [ ] 통합 테스트: WebApplicationFactory, TestServer, Testcontainers
- [ ] Aspire 테스트(Aspire.Hosting.Testing)
- [ ] 아키텍처 테스트(NetArchTest), mutation testing(Stryker), 커버리지 해석
- [ ] property-based testing, 부하 테스트(k6/NBomber)

## Phase 7 — Architecture & Design
- [ ] Clean/Onion/Hexagonal, Vertical Slice — 적용 기준
- [ ] DDD: aggregate, value object, domain event, bounded context
- [ ] CQRS, MediatR식 파이프라인(과 라이브러리 없이 구현), result vs exception
- [ ] SOLID 실전, 의존성 역전, anti-corruption layer
- [ ] 모듈러 모놀리스 vs 마이크로서비스 — 결정과 비용

## Phase 8 — Distributed Systems Foundations
- [ ] 부분 실패, 네트워크 오류 가정(fallacies), 일관성 모델, CAP/PACELC
- [ ] 회복탄력성: retry+backoff+jitter, circuit breaker, timeout, bulkhead (Http.Resilience/Polly)
- [ ] 메시징: queue vs topic, at-least-once/exactly-once, 멱등성, saga
- [ ] 서비스 간 통신, API gateway, service discovery, 로드밸런싱
- [ ] 관측성 이론: logs/metrics/traces, 분산에서 trace의 중요성

## Phase 9 — .NET Aspire (차별화 포인트)
- [ ] Aspire의 정체: 개발시점 오케스트레이션+통합+툴링 (런타임/PaaS 아님)
- [ ] AppHost: 앱 모델, DistributedApplication, AddProject, WithReference, 자동 연결문자열/디스커버리
- [ ] Integrations: hosting vs client, Redis/PostgreSQL/RabbitMQ/Azure, 자동 health/telemetry/resilience
- [ ] Service discovery: WithReference + Microsoft.Extensions.ServiceDiscovery
- [ ] ServiceDefaults: AddServiceDefaults()가 묶어주는 것과 확장
- [ ] Aspire Dashboard: 로그/트레이스/메트릭으로 분산 흐름 디버깅
- [ ] 로컬 오케스트레이션: 컨테이너/프로젝트 실행, parameters/secrets, WaitFor/health gating
- [ ] 커스텀 resource/integration 작성
- [ ] 배포: azd, manifest, Azure Container Apps/Kubernetes, 프로덕션에서 Aspire의 경계
- [ ] Aspire 테스트(DistributedApplicationTestingBuilder)
- [ ] (캡스톤) 멀티서비스 Aspire 솔루션 구축

## Phase 10 — Observability & Production Excellence
- [ ] OpenTelemetry 심화: trace/span/baggage, metrics, logs, exporter(OTLP), 샘플링, 상관관계
- [ ] Health check(liveness/readiness), graceful degradation
- [ ] 컨테이너화: multi-stage Dockerfile, dotnet publish 컨테이너, non-root/distroless, Native AOT 트레이드오프
- [ ] CI/CD: GitHub Actions build/test/publish, 환경 승격, 안전한 마이그레이션
- [ ] 프로덕션 설정/secrets, feature flag
- [ ] 부하 하 성능 튜닝, 용량 산정, trace로 인시던트 디버깅
- [ ] 보안 리뷰 마인드셋, NuGet 공급망 위생

## Phase 11 — Mastery & Synthesis (Capstone)
- [ ] 프로덕션급 멀티서비스 관측가능 시스템을 Aspire로 처음부터 구축
- [ ] ADR로 모든 선택 정당화
- [ ] 자기주도 성능/회복탄력성 하드닝
- [ ] 개념 하나를 직접 튜토리얼로 작성(가르치기 = 숙달의 최종 시험)
