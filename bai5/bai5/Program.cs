using System;

public class TemperatureConverter
{
    public static void Main()
    {
        Console.WriteLine("1. Tu Celsius sang Fahrenheit");
        Console.WriteLine("2. Tu Fahrenheit sang Celsius");
   
        string choice = Console.ReadLine();

        Console.Write("Nhap gia tri nhiet do: ");
        double a = double.Parse(Console.ReadLine());

        if (choice == "1")
        {
            double fahrenheit = (a * 9 / 5) + 32;
            Console.WriteLine($"{a}°C = {fahrenheit:F2}°F");
        }
        else 
        {
 
            double celsius = (a - 32) * 5 / 9;
            Console.WriteLine($"{a}°F = {celsius:F2}°C");
        }
        
    }
}