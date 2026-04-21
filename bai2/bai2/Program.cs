Console.Write("Nhap a: ");
int a = int.Parse(Console.ReadLine());

Console.Write("Nhap b: ");
int b = int.Parse(Console.ReadLine());
int temp = a;
a = b;
b = temp;
Console.WriteLine($" {a} {b}");