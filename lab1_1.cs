// высокий 30
//Console.WriteLine("Введите x: ");
//double x = double.Parse(Console.ReadLine());
//double k = (Math.Sqrt(Math.Pow(3 + x, 1.0/5) - Math.Log(x))) / (Math.Exp(0) + Math.Asin(6 * x * x));
//Console.WriteLine($"K={k:F2}");

// база 14
Console.Write("Введите x:");
double x = double.Parse(Console.ReadLine());
Console.Write("Введите y: ");
double y = double.Parse(Console.ReadLine());
double r = Math.Abs(Math.Sqrt(Math.Pow(Math.Sin(y), 2)) + 6.835 + Math.Exp(x));
Console.WriteLine($"r={r:F2}");