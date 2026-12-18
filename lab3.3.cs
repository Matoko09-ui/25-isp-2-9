using System;

class Program
{
    static void Main()
    {
        double x = double.Parse(Console.ReadLine());
        double epsilon = double.Parse(Console.ReadLine());

        double sum = 0, term;
        int k = 0, iterations = 0;

        do
        {
            term = Math.Sin((2 * k + 1) * x) / (2 * k + 1);
            sum += term;
            iterations++;
            k++;
        } while (Math.Abs(term) >= epsilon);

        Console.WriteLine($"S = {sum:F6}, членов = {iterations}");
        Console.ReadKey();
    }
}