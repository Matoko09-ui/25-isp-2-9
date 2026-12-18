using System.ComponentModel.Design;
using System.Globalization;

//Console.Write("Введите число: ");
//int n = int.Parse(Console.ReadLine());
//int k3 = 0;
//int klast = 0;
//int kOdd = 0;
//int sumGreater5 = 0;
//long multGreater7 = 1;
//int k05 = 0;
//int last = n % 10;
//while (n != 0) ;
//{
//    int temp = n % 10;
//    if (temp == 3) k3++;
//    if(temp == last) klast++;
//    if (temp % 2 == 0) kOdd++;
//    if (temp > 5) sumGreater5 += temp;
//    if (temp>7) multGreater7 *= temp;
//    if (temp == 0 || temp == 5) k05++;
//    n /= 10;
//}
//Console.WriteLine($"Количество 3: {k3}");
//Console.WriteLine($"Последняя цифра встречается: {klast}");
//Console.WriteLine($"Количество четных:{kOdd}");
//Console.WriteLine($"Сумма больше 5: {sumGreater5}");
//Console.WriteLine($"Произведение его цифр, больших семи: {multGreater7}");
//Console.WriteLine($"Встречаются цифры 0 и 56 {k05}");


//for (int i = 1; i <= 9; i++)
//{
//    for(int j = 1; j <= 9; j++) 
//    {
//        Console.WriteLine($"{i}+{j}={i*j}");
//    }
//    Console.WriteLine();
//}


//Средний уровень вариант 16

Console.Write("Введите число n ( от 1 до 1000) : ");
int n = int.Parse(Console.ReadLine());
Console.Write("Введите число m: ");
int m = int.Parse(Console.ReadLine());
if (n >= 1 && n <= 1000)
{
    int result = n / m;
    int square = result * result;
    Console.WriteLine($"Результат: {square}");
}
else Console.Write("Число больше или меньше допустимого");
