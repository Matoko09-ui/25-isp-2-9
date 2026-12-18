using System;

class Program
{
    static void Main()
    {
        int n = 7;
        double[,] a = new double[n, n];

        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
                a[i, j] = i * n + j + 1;

        for (int i = 0; i < n; i++)
        {
            double t = a[i, i];
            a[i, i] = a[i, n - 1 - i];
            a[i, n - 1 - i] = t;
        }

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
                Console.Write($"{a[i, j],6:F1}");
            Console.WriteLine();
        }

        Console.ReadKey();
    }
}