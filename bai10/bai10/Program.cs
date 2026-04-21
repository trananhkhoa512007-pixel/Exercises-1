using System;

public class DateConverter
{
    public static void Main()
    {
        Console.Write("Nhap tong so ngay: ");
        double s = double.Parse(Console.ReadLine());
        {
           
            TimeSpan ts = TimeSpan.FromDays(s);
            int years = (int)(s / 365);
            int weeks = (int)((s % 365) / 7);
            int days = (int)((s % 365) % 7);


            Console.WriteLine($"{s} ngay tuong duong voi:");
            Console.WriteLine($"So nam: {years}");
            Console.WriteLine($"So tuan: {weeks}");
            Console.WriteLine($"So ngay le: {days}");
        }
        
    }
}