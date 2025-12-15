using System;
using System.Collections.Generic;

class labla5
{
    static void Main()
    {
        Console.WriteLine("----------------------------------------------------");
        
        List<double> array = new List<double> { -1.5, 0.1, 12, 0, -2.2, 0.5, -1, 0.3 };
        
        Console.Write("[");
        for (int i = 0; i < array.Count; i++)
        {
            Console.Write(array[i]);
            if (i < array.Count - 1)
            {
                Console.Write(", ");
            }
        }
        Console.WriteLine("]");
        
        //- - - - - - - - - - - - - - - - - - - - - - - - - - -
        double arrayMin = array[0];
        for (int i = 1; i < array.Count; i++)
        {
            if (array[i] < arrayMin)
            {
                arrayMin = array[i];
            }
        }
        Console.WriteLine("minimalnae znachenie massiva: " + arrayMin);
        
        //- - - - - - - - - - - - - - - - - - - - - - - - - - -
        double arrayMax = array[0];
        for (int i = 1; i < array.Count; i++)
        {
            if (array[i] > arrayMax)
            {
                arrayMax = array[i];
            }
        }
        Console.WriteLine("maksimalnae znachenie massiva: " + arrayMax);
        
        //- - - - - - - - - - - - - - - - - - - - - - - - - - -
        for (int i = 0; i < array.Count; i++)
        {
            if (array[i] <= 0)
            {
                array[i] = arrayMin;
            }
            else
            {
                array[i] = arrayMax;
            }
        }
        
        //- - - - - - - - - - - - - - - - - - - - - - - - - - -
        Console.WriteLine("- - - - - - - - - - - - - - - - - - - - - - - - - - -");
        Console.Write("izmenenni massiv: [");
        for (int i = 0; i < array.Count; i++)
        {
            Console.Write(array[i]);
            if (i < array.Count - 1)
            {
                Console.Write(", ");
            }
        }
        Console.WriteLine("]");
        Console.WriteLine("- - - - - - - - - - - - - - - - - - - - - - - - - - -");
        Console.WriteLine("----------------------------------------------------");
        Console.WriteLine("----------------------------------------------------");
    }
}