using System;
using System.Collections.Generic;

class labla6
{
    static void Main()
    {
        Console.WriteLine("----------------------------------------------------");
        
        List<List<double>> array = new List<List<double>>()
        {
            new List<double> {1, 15, 24, 8, 17},   // 0
            new List<double> {23, 7, 16, 5, 14},   // 1
            new List<double> {20, 4, 13, 22, 6},   // 2
            new List<double> {12, 21, 10, 19, 3},  // 3
            new List<double> {9, 18, 2, 11, 25}    // 4
        };
        for (int i = 0; i < array.Count; i++)
        {
            Console.Write("[");
            for (int j = 0; j < array[i].Count; j++)
            {
                Console.Write(array[i][j]);
                if (j < array[i].Count - 1)
                {
                    Console.Write(", ");
                }
            }
            Console.WriteLine("]");
        }
        
        //------------------------------------------------
        int str1 = 0, stl1 = 0, diag1 = 0;
        int str2 = 0, stl2 = 0, diag2 = 0;
        int str3 = 0, stl3 = 0;
        int str4 = 0, stl4 = 0;
        int str5 = 0, stl5 = 0;
        //------------------------------------------------
        
        for (int i = 0; i < array.Count; i++)
        {
            for (int j = 0; j < array[i].Count; j++)
            {
                //------------------------------------------------
                if (i == j)
                {
                    diag1 += (int)array[i][j];
                }
                if (i + j == array.Count - 1)
                {
                    diag2 += (int)array[i][j];
                }
                //------------------------------------------------
                if (j == 0)
                {
                    str1 += (int)array[i][j];
                }
                if (j == 1)
                {
                    str2 += (int)array[i][j];
                }
                if (j == 2)
                {
                    str3 += (int)array[i][j];
                }
                if (j == 3)
                {
                    str4 += (int)array[i][j];
                }
                if (j == 4)
                {
                    str5 += (int)array[i][j];
                }
                //------------------------------------------------
                if (i == 0)
                {
                    stl1 += (int)array[i][j];
                }
                if (i == 1)
                {
                    stl2 += (int)array[i][j];
                }
                if (i == 2)
                {
                    stl3 += (int)array[i][j];
                }
                if (i == 3)
                {
                    stl4 += (int)array[i][j];
                }
                if (i == 4)
                {
                    stl5 += (int)array[i][j];
                }
            }
        }
        
        Console.WriteLine("Symma pervoi stroki:        " + str1);
        Console.WriteLine("Symma vtoroi stroki:        " + str2);
        Console.WriteLine("Symma tretiei stroki:       " + str3);
        Console.WriteLine("Symma chetvertoi stroki:    " + str4);
        Console.WriteLine("Symma pyatoi stroki:        " + str5);
        Console.WriteLine("- - - - - - - - - - - - - - - - - - - - - - - - - - -");
        Console.WriteLine("Symma pervogo stolbtsa:     " + stl1);
        Console.WriteLine("Symma vtorogo stolbsa:      " + stl2);
        Console.WriteLine("Symma tretiego stolbsa:     " + stl3);
        Console.WriteLine("Symma chetvertogo stolbsa:  " + stl4);
        Console.WriteLine("Symma pyatogo stolbsa:      " + stl5);
        Console.WriteLine("- - - - - - - - - - - - - - - - - - - - - - - - - - -");
        Console.WriteLine("Symma pervoi diagonali:     " + diag1);
        Console.WriteLine("Symma vtoroi diagonali:     " + diag2);
        Console.WriteLine("- - - - - - - - - - - - - - - - - - - - - - - - - - -");
        
        if (str1 == str2 && 
            str2 == str3 && 
            str3 == str4 && 
            str4 == str5 && 
            str5 == stl1 && 
            stl1 == stl2 && 
            stl2 == stl3 && 
            stl3 == stl4 && 
            stl4 == stl5 && 
            stl5 == diag1 && 
            diag1 == diag2)
        {
            Console.WriteLine("Vse sovpalo!!! Matritsa yavlyaetsa magicheskim kvadratom >3");
        }
        else
        {
            Console.WriteLine("Symmi ni sovpali, mitritsa ni yavlyaetsa magicheskim kvadratom :(");
        }
        
        Console.WriteLine("- - - - - - - - - - - - - - - - - - - - - - - - - - -");
        Console.WriteLine("--------------------konetz!!-------------------------");
        Console.WriteLine("----------------------------------------------------");
        Console.WriteLine("----------------------------------------------------");
    }
}