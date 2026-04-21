using System;

public class Program
{
    public static void Main()
    {
        double pi = 3.14;

        Console.Write("Nhap ban kinh r: ");
       
        double r = double.Parse(Console.ReadLine());

        double area = pi * r * r;

       
        Console.WriteLine($"Dien tich la: {area:F2}");
    }
}