using System;

class Program
{
    static void Main()
    {
        double A = double.Parse(Console.ReadLine());
        double B = double.Parse(Console.ReadLine());
        int N = int.Parse(Console.ReadLine());

        if (A >= B || N <= 2) { Console.WriteLine("Ошибка"); return; }

        double H = (B - A) / (N - 1);
        Console.WriteLine($"H = {H:F4}");
        for (int i = 0; i < N; i++)
            Console.WriteLine($"x[{i}] = {A + i * H:F4}");

        Console.ReadKey();
    }
}