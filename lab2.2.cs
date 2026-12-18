using System;

class Program
{
    static void Main()
    {
        double[] A = { -3, 58, -8 };
        double[] B = { 3.5, 27, -35 };
        double[] C = { 0.1, -87, 42 };

        for (int i = 0; i < 3; i++)
        {
            double sum = A[i] + B[i] + C[i];
            if (sum > 0) { A[i] *= 2; B[i] *= 2; C[i] *= 2; }
            else { A[i] = B[i] = C[i] = 0; }
            Console.WriteLine($"A={A[i]}, B={B[i]}, C={C[i]}");
        }
        Console.ReadKey();
    }
}
