using CSharpMastery.Immutability;   // ← 다른 네임스페이스의 타입(Money 등)을 가져온다

namespace CSharpMastery;

struct Point
{
    public int X;
}

class Box
{
    public int X;
}

class Program
{
    static void MutatePoint(Point p)
    {
        p.X = 999;
    }

    static void MutateBox(Box b)
    {
        b.X = 999;
    }

    static void Main()
    {
        // Value Type
        var point = new Point() { X = 1 };
        MutatePoint(point);
        Console.WriteLine($"Point  :  {point.X}");

        // Reference Type
        var box = new Box() { X = 1 };
        MutateBox(box);
        Console.WriteLine($"Box:  {box.X}");

        // 작고 자주 생성되고 복사된다
        Money a = new Money(1000, "KRW");
        Money b = new Money(1000, "KRW");

        Console.WriteLine($"a equal b {a == b}");

        Money c = a with { Amount = 3000 };
        Console.WriteLine($"a is {a}, c is {c}");
    }
}
