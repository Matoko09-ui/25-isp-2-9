using System;

class Program
{
    static void Main()
    {
        int X = int.Parse(Console.ReadLine());
        int Y = int.Parse(Console.ReadLine());
        int Z = int.Parse(Console.ReadLine());
        bool r = (X % 5 == 0) ^ (Y % 5 == 0) ^ (Z % 5 == 0);
        Console.WriteLine(r ? "ИСТИННО" : "ЛОЖНО");
    }
}