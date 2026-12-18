using System;
using System.Text;

class Program
{
    static void Main()
    {
        string s = Console.ReadLine();
        StringBuilder result = new StringBuilder();

        for (int i = 0; i < s.Length; i++)
        {
            if (s[i] == '.')
                result.Append('.');
            result.Append(s[i]);
        }

        Console.WriteLine(result.ToString());
        Console.ReadKey();
    }
}