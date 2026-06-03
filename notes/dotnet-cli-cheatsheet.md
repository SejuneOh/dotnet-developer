# .NET CLI 치트시트 (터미널에서 직접 쓰기)

> `dotnet` 명령은 **SDK CLI**입니다. 형식: `dotnet <command> [arguments] [options]`
> 도움말은 언제나 `dotnet <command> --help` (예: `dotnet new --help`).

## 0. 환경 확인
```bash
dotnet --version          # 현재 사용 중인 SDK 버전
dotnet --list-sdks        # 설치된 모든 SDK
dotnet --list-runtimes    # 설치된 런타임
dotnet --info             # 전체 환경 정보 (RID, 경로 등)
```

## 1. 프로젝트/솔루션 생성 (`dotnet new`)
```bash
dotnet new list                         # 사용 가능한 템플릿 전체 목록
dotnet new console   -o MyApp           # 콘솔 앱
dotnet new classlib  -o MyLib           # 클래스 라이브러리
dotnet new webapi    -o MyApi           # ASP.NET Core Web API
dotnet new web       -o MyWeb           # 최소(minimal) 웹 앱
dotnet new worker    -o MyWorker        # 백그라운드 Worker 서비스
dotnet new xunit     -o MyTests         # xUnit 테스트 프로젝트
dotnet new gitignore                    # .NET용 .gitignore 생성
dotnet new globaljson --sdk-version 8.0.203   # SDK 버전 고정(global.json)

# 옵션 예시
dotnet new console -o MyApp -f net8.0   # 대상 프레임워크 지정
dotnet new webapi  -o MyApi --use-controllers   # 컨트롤러 기반(기본은 minimal)
```

## 2. 솔루션(.sln) 관리 — 여러 프로젝트 묶기
```bash
dotnet new sln -n MySolution            # 솔루션 파일 생성
dotnet sln add MyApi/MyApi.csproj       # 솔루션에 프로젝트 추가
dotnet sln add **/*.csproj              # 하위 모든 프로젝트 추가
dotnet sln list                         # 솔루션에 포함된 프로젝트 목록
dotnet sln remove MyLib/MyLib.csproj    # 제거
```

## 3. 프로젝트 참조 & 패키지
```bash
# 프로젝트 간 참조 (MyApi가 MyLib를 사용)
dotnet add MyApi/MyApi.csproj reference MyLib/MyLib.csproj

# NuGet 패키지 추가/삭제
dotnet add package Serilog                       # 최신 안정 버전
dotnet add package Serilog --version 4.0.0       # 특정 버전
dotnet remove package Serilog
dotnet list package                              # 설치된 패키지 목록
dotnet list package --outdated                   # 업데이트 가능한 패키지
dotnet list package --vulnerable                 # 취약점 있는 패키지(보안)
```

## 4. 빌드 / 실행 / 정리
```bash
dotnet restore            # 의존성 복원 (보통 build/run이 자동 수행)
dotnet build              # 빌드 (기본 Debug)
dotnet build -c Release   # Release 빌드
dotnet run                # 현재 폴더 프로젝트 실행
dotnet run --project MyApi/MyApi.csproj          # 특정 프로젝트 실행
dotnet run -- arg1 arg2   # 앱에 인자 전달 ('--' 뒤는 앱으로 감)
dotnet clean              # 빌드 산출물(bin/obj) 정리
dotnet watch run          # 파일 변경 시 자동 재빌드/재실행 (개발 핵심!)
dotnet watch test         # 변경 시 자동 테스트
```

## 5. 테스트
```bash
dotnet test                              # 솔루션/프로젝트 테스트 실행
dotnet test --filter "FullyQualifiedName~OrderService"   # 이름 필터
dotnet test --collect:"XPlat Code Coverage"              # 커버리지 수집
dotnet test -l "console;verbosity=detailed"              # 상세 로그
```

## 6. 게시(배포) & 컨테이너
```bash
dotnet publish -c Release -o ./publish   # 배포용 산출물 생성
dotnet publish -c Release -r linux-x64 --self-contained   # 런타임 포함 단일 배포
dotnet publish -c Release -p:PublishSingleFile=true       # 단일 실행파일
dotnet publish -t:PublishContainer       # 컨테이너 이미지로 게시(SDK 내장)
```

## 7. EF Core 도구 (전역 도구 설치 필요)
```bash
dotnet tool install --global dotnet-ef         # EF CLI 설치(최초 1회)
dotnet tool update  --global dotnet-ef         # 업데이트
dotnet ef migrations add InitialCreate         # 마이그레이션 추가
dotnet ef migrations list                      # 마이그레이션 목록
dotnet ef database update                      # DB에 마이그레이션 적용
dotnet ef database update PreviousMigration    # 특정 시점으로 롤백
dotnet ef migrations remove                    # 마지막 마이그레이션 제거(미적용 시)
dotnet ef dbcontext info                       # DbContext 정보
```

## 8. 진단/성능 도구 (전역 도구)
```bash
dotnet tool install --global dotnet-counters   # 실시간 성능 카운터
dotnet tool install --global dotnet-trace      # 트레이스 수집
dotnet tool install --global dotnet-gcdump     # GC 힙 덤프
dotnet tool install --global dotnet-dump       # 프로세스 덤프
dotnet tool list --global                      # 설치된 전역 도구 목록
```

## 9. 사용자 비밀(User Secrets) — 개발용 민감정보
```bash
dotnet user-secrets init                        # 프로젝트에 secrets 활성화
dotnet user-secrets set "Db:Password" "p@ss"    # 비밀 저장(소스에 안 들어감)
dotnet user-secrets list                        # 목록
```

---
### 자주 쓰는 흐름 (multi-project 솔루션 시작)
```bash
dotnet new sln -n Shop
dotnet new webapi   -o src/Shop.Api
dotnet new classlib -o src/Shop.Domain
dotnet new xunit    -o tests/Shop.Tests
dotnet sln add src/Shop.Api src/Shop.Domain tests/Shop.Tests
dotnet add src/Shop.Api reference src/Shop.Domain
dotnet add tests/Shop.Tests reference src/Shop.Domain
dotnet build
```
