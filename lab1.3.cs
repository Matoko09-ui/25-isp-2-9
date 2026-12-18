using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите трёхзначное число: ");
        int n = int.Parse(Console.ReadLine());
        int r = (n / 100) * 100 + (n % 10) * 10 + (n / 10) % 10;
        Console.WriteLine($"Исходное: {n}, Новое: {r}");
        Console.ReadKey();
    }
}
