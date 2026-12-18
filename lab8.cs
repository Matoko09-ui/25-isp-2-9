using System;

class Program
{
    static void Main()
    {
        DateTime date = DateTime.Parse(Console.ReadLine());
        int d = (int)date.DayOfWeek;
        Console.WriteLine($"{date.ToShortDateString()}: {date.DayOfWeek} ({d == 0 ? 7 : d})");

        int birthDay = int.Parse(Console.ReadLine());
        int birthMonth = int.Parse(Console.ReadLine());

        DateTime today = DateTime.Now;
        DateTime birthday = new DateTime(today.Year, birthMonth, birthDay);
        int days = (birthday - today).Days;

        if (days == 0) Console.WriteLine("Сегодня ДР!");
        else if (days > 0) Console.WriteLine($"До ДР: {days} дн.");
        else Console.WriteLine($"После ДР: {-days} дн.");

        Console.ReadKey();
    }
}