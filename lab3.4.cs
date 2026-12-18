using System;

class Program
{
    static void Main()
    {
        for (double x = -2.5; x <= 5; x += 0.5)
        {
            double y;
            if (x > 4)
            {
                double t = Math.Tan(x * x - 1);
                y = t >= 0 ? Math.Sqrt(t) : double.NaN;
            }
            else if (x >= 0)
                y = -2 * x;
            else
                y = Math.Exp(Math.Cos(x));

            Console.WriteLine($"{x,10:F2}\t{(double.IsNaN(y) ? "не определено" : y.ToString("F4")),15}");
        }
        Console.ReadKey();
    }
}