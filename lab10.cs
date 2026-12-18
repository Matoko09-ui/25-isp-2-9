using System;

namespace Task11_Trapezoid
{
    class Program
    {
        static double Area(int a, int b, int h)
        {
            return (a + b) / 2.0 * h;
        }

        static void Main()
        {
            Console.Write("a = ");
            int a = int.Parse(Console.ReadLine());
            Console.Write("b = ");
            int b = int.Parse(Console.ReadLine());
            Console.Write("h = ");
            int h = int.Parse(Console.ReadLine());

            double area = Area(a, b, h);
            Console.WriteLine($"Площадь трапеции: {area:F2}");
            Console.ReadKey();
        }
    }
}