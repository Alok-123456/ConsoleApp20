using System;

class Program
{
    static void Main()
    {
       
        int[] measurements = { 2, 4, 6, 8 };
        int factor = 3;

       
        Console.WriteLine("Original Measurements:");
        PrintArray(measurements);

        
        for (int i = 0; i < measurements.Length; i++)
        {
            measurements[i] *= factor;
        }

       
        Console.WriteLine("Adjusted Measurements:");
        PrintArray(measurements);
    }

    static void PrintArray(int[] array)
    {
        foreach (var item in array)
        {
            Console.Write(item + " ");
        }
        Console.WriteLine();
    }
}
