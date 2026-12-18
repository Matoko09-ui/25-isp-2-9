using System;

class Program
{
    static void Main()
    {
        char[] arr = new char[11];

        for (int i = 0; i < 11; i++)
            arr[i] = Console.ReadLine()[0];

        for (int i = 0; i < 11; i++)
            if (char.IsLower(arr[i]))
                arr[i] = char.ToUpper(arr[i]);

        for (int i = 0; i < 11; i++)
            Console.Write(arr[i] + " ");

        Console.ReadKey();
    }
}