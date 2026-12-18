using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Сколько бит в одном байте?\n1) 4\n2) 8\n3) 16");
        string a = Console.ReadLine();
        Console.WriteLine(a == "2" ? "Верно!" : "Неверно. Правильный ответ: 2) 8 бит");
        Console.ReadKey();
    }
}