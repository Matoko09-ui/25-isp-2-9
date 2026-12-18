using System;

class Program
{
    static double HalfSum(int a, int b)
    {
        return (a + b) / 2.0;
    }

    static void Main()
    {
        int a = int.Parse(Console.ReadLine());
        int b = int.Parse(Console.ReadLine());

        Console.WriteLine($"{HalfSum(a, b):F2}");
        Console.ReadKey();
    }
}