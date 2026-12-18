using System;

namespace Task11_Spectacle
{
    class Program
    {
        static void Main()
        {
            Console.Write("Название спектакля: ");
            string name = Console.ReadLine();

            Console.Write("Число зрителей в начале (n1): ");
            int n1 = int.Parse(Console.ReadLine());

            Console.Write("Число зрителей в конце (n2): ");
            int n2 = int.Parse(Console.ReadLine());

            Console.Write("Год написания пьесы (P): ");
            int P = int.Parse(Console.ReadLine());

            double Q = (double)(n2 - n1) / n1;

            int T = DateTime.Now.Year;
            double Qp = Q * (T - P + 1);

            Console.WriteLine($"\nСпектакль: {name}");
            Console.WriteLine($"Q = {Q:F4}");
            Console.WriteLine($"Текущий год T = {T}");
            Console.WriteLine($"Qp = {Qp:F4}");

            Console.ReadKey();
        }
    }
}