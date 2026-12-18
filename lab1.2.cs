using System;

class Program
//Вариант 14 средний уровень
{
    static void Main()
    {
        double b = 6, k = 3.4;
        double t = b * b + k * k * k;
        double a = Math.Sqrt(b + t);
        double y = Math.Pow(Math.Sin(a * a + b * b), 4);

        Console.WriteLine($"t = {t:F4}\na = {a:F4}\ny = {y:F4}");
        Console.ReadKey();
    }
}