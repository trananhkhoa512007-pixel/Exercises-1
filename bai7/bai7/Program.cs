using System;

public class ASCIIConverter
{
    public static void Main()
    {
     
        Console.Write("Nhap mot ky tu: ");

        
        char character = Console.ReadKey().KeyChar;


        int b = (int)character;

     
        Console.WriteLine($"\nMa ASCII cua '{character}' la: {b}");
    }
}