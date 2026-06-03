namespace CSharpMastery.Immutability;

// 생성 시에만 할당 가능, 이후에는 읽기 전용
public class Person
{
    public string Name { get; init; } = "";
}
