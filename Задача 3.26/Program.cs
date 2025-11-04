
Console.Write("Введите трёхзначное число: ");
double y = Convert.ToDouble(Console.ReadLine());

double o;
o = (y / 100);
double p = Math.Round(o, 0);
double t;
t = (y / 10);
double i = Math.Round(t, 0) - 10;
double n;
n = (y % 10);
double b = Math.Round(n, 0);
double z = p * 2;
double x = i * 2;
double m = b * 2;

if (y > 99 & y < 1000)
{
    Console.WriteLine($"{p} {z} {i} {x} {b} {m}.");
}
else
{
    Console.WriteLine($"Извините, вы не то ввели.");
}