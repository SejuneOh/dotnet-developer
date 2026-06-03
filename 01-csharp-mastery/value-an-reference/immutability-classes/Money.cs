namespace CSharpMastery.Immutability;

// 값 객체 + 빠른 구조적 동등
public record struct Money(decimal Amount, string Currency);
