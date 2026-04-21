using System;

public class Program
{
    public static void Main()
    {

        Console.Write("Nhap so feet: ");
        

  
        double feet = double.Parse(Console.ReadLine());

   
        double meters = feet * 0.3048;


        Console.WriteLine(feet + " feet = " + meters + " met");
    }
}