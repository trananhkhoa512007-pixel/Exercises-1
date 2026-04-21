using System;

public class Program
{
    public static void Main()
    {
       

        Console.Write("Nhap canh: ");

        double a = double.Parse(Console.ReadLine());

        double area = a * a;


        Console.WriteLine($"Dien tich la: {area:F2}");
    }
}