using System;

public class DataTypeSize
{
    public static void Main()
    {
        Console.WriteLine("1. int:     " + sizeof(int) + " bytes");
        Console.WriteLine("2. long:    " + sizeof(long) + " bytes");
        Console.WriteLine("3. float:   " + sizeof(float) + " bytes");
        Console.WriteLine("4. double:  " + sizeof(double) + " bytes");
        Console.WriteLine("5. decimal: " + sizeof(decimal) + " bytes");
        Console.WriteLine("6. char:    " + sizeof(char) + " bytes");
        Console.WriteLine("7. bool:    " + sizeof(bool) + " byte");
        Console.ReadKey();
    }
}