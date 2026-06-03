# 01-csharp-mastery — 핵심 노트

이 모듈에서 배운 핵심 개념, 내부 동작, 트레이드오프를 정리합니다.
실습 코드는 같은 폴더에 작성합니다. 자세한 학습 목표는 ../CURRICULUM.md 참고.

## 핵심 정리

- value type : int, double, bool, enum, struct        <!-- ✅ 교정: string 제거 -->
  - Storage memory type : 보통 Stack (단, **class의 필드로 들어가면 Heap에 인라인**) <!-- ✅ 교정 -->
- reference type : class, **string**, array, record   <!-- ✅ string은 reference type! -->
  - Storage memory type : Heap Memory

> [!Important]
> **string은 reference type이다.** 단지 immutable(불변)이라 "값처럼" 동작할 뿐.
> "수정"처럼 보이는 연산은 사실 새 string 객체를 만들어 재할당하는 것.

> [!Note]
> How to copy
> value 타입 같은 경우에는 값 자체가 복사되고, 메서드에서 값이 변경되어도 원본 값의 영향이 없다
> reference 타입 같은 경우에는 변수의 주소 값 자체가 복사되어 원본의 영향을 끼친다.

Stack : 빠르고, 메서드가 끝나면 자동 정리 (GC 무관)
Heap : GC가 메모리 관리를 하고, 많이 할당할수록 GC 부하가 커진다. 값 타입을 잘 써서 힙 할당을 줄이는 것도 최적화 방법.

> ⚠️ 흔한 오해: "값 타입 = 항상 스택" (X). 본질은 스택/힙이 아니라 **복사 의미론(copy semantics)**.
> 지역 변수면 스택, class 필드면 힙, 배열 원소면 힙 안의 배열에 연속 저장.

## Reference ref, in, out

```csharp
static void MutatePointByRef(ref Point p) => p.X = 999; // 이제 원본이 바뀜
static void Init(out int x) => x = 42;                  // out: 메서드가 반드시 값을 채워야 함
static void ReadOnly(in Point p) { /* p를 수정 불가, 큰 struct 복사 비용 절약 */ }
```

- ref: 양방향. out: 출력 전용(메서드가 채움). in: 읽기 전용 참조(큰 struct를 복사 없이 넘겨 성능 ↑).

### 어떤 타입으로 만들까?

| 키워드 | 종류 | 동등성 기본값 | 가변성 권장 | 전형적 용도 |
|---|---|---|---|---|
| class | 참조 | 참조 동등 | 가변 OK | 식별자(Id)를 가진 엔티티, 서비스, 큰 객체 |
| struct | 값 | 구조적(느림) | 불변 권장 | 작고(≤16바이트 권장) 자주 만드는 값 |
| record (= record class) | 참조 | 구조적(자동) | 불변 권장 | DTO, 메시지, 불변 데이터 묶음 |
| record struct | 값 | 구조적(자동, 빠름) | 불변 권장 | 작은 불변 값 객체 (좌표, 돈, 범위) |

## record가 자동 생성해주는 3가지 (← "막혔던 점" 해결)

`record PersonRec(string Name, int Age);` 한 줄이면 컴파일러가 아래를 대신 구현해 준다.

### 1) 구조적 동등성 (Structural Equality)
"모든 속성 값이 같으면 == 가 true". 일반 class는 기본이 참조 동등(같은 객체여야 true).
```csharp
new PersonRec("Kim",30) == new PersonRec("Kim",30)  // True  (record)
// 같은 내용의 class 두 개는 == → False (다른 객체)
```
→ 내부적으로 Equals / GetHashCode / ==,!= 를 모든 속성 비교로 자동 구현.
→ Money a == b 가 True였던 이유.

### 2) ToString 자동 생성
class는 타입명만 찍지만, record는 속성을 읽기 좋게 출력.
```csharp
Console.WriteLine(new PersonRec("Kim",30));  // PersonRec { Name = Kim, Age = 30 }
```
→ 로그/디버깅에 매우 유리. (Money 출력이 예뻤던 이유)

### 3) 분해 (Deconstruction)
객체를 여러 변수로 한 번에 풀기 (Deconstruct 자동 생성).
```csharp
var (name, age) = new PersonRec("Kim",30);   // name="Kim", age=30
```

> 영어: 이 3종 세트 = "value-based semantics" / "compiler-generated members".

## 트레이드오프 & "언제 쓰면 안 되는가"

- **가변 struct(mutable struct)는 금지.** struct는 복사되므로 "바꿨는데 사본만 바뀐" 추적 불가 버그를 만든다 → struct/record struct는 readonly·init로 불변 설계.
- **큰 struct는 복사 비용** 발생 → 16바이트 넘으면 class/record(참조) 고려, 꼭 값 타입이어야 하면 `in`으로 전달.
- **박싱(boxing) 주의:** 값 타입을 object/인터페이스로 다루면 힙 할당+복사 발생. 루프 안 박싱은 GC 부하. → 제네릭(List<int>)으로 회피.
- **record를 엔티티로 쓰지 말 것:** EF 엔티티는 식별자(Id)로 동일성이 정해지고 가변 추적이 필요 → class가 맞다. record의 값 동등성은 엔티티 의미와 충돌.
- 기본 ValueType.Equals는 리플렉션 기반이라 느림 → 성능 경로의 struct는 record struct 또는 IEquatable<T> 구현.
