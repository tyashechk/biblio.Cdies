using System;
using System.Collections.Generic;

class labla3
{
    struct Point
    {
        public double x;
        public double y;
        
        public Point(double x, double y)
        {
            this.x = x;
            this.y = y;
        }
    }

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        List<Point> positivY = new List<Point>();
        
        Console.WriteLine("--------------------------------------");

        // Часть 1: Цикл for
        Console.WriteLine("\n=== Цикл FOR ===");
        for (double x = -4; x <= 4; x += 0.5)
        {
            double y;
            if (x <= 0)
            {
                y = Math.Pow(x, 2) - 1;
            }
            else if (x > 0 && x <= 1.5)
            {
                y = Math.Cos(x);
            }
            else
            {
                y = Math.Sin(x - 1);
            }
            
            if (y > 0)
            {
                positivY.Add(new Point(x, y));
            }
            Console.WriteLine($"x = {x,6:F1}          y = {y,10:F6}");
        }
        
        Console.WriteLine("- - - - - - - - - - - - - - - - - - - - - - - - - - -");
        Console.WriteLine($"Poloshitelnie znachenia funkcii :  {positivY.Count}");
        Console.WriteLine("- - - - - - - - - - - - - - - - - - - - - - - - - - -");
        Console.WriteLine("----------------------------------------------------");
        Console.WriteLine("----------------------------------------------------");

        // Часть 2: Цикл while
        Console.WriteLine("\n=== Цикл WHILE ===");
        double xWhile = -4;
        positivY.Clear();

        while (xWhile <= 4)
        {
            double y;
            if (xWhile <= 0)
            {
                y = Math.Pow(xWhile, 2) - 1;
            }
            else if (xWhile > 0 && xWhile <= 1.5)
            {
                y = Math.Cos(xWhile);
            }
            else
            {
                y = Math.Sin(xWhile - 1);
            }
            
            if (y > 0)
            {
                positivY.Add(new Point(xWhile, y));
            }
            
            Console.WriteLine($"x = {xWhile,6:F1}          y = {y,10:F6}");
            xWhile += 0.5;
        }
        
        Console.WriteLine("- - - - - - - - - - - - - - - - - - - - - - - - - - -");
        Console.WriteLine($"Poloshitelnie znachenia funkcii :  {positivY.Count}");
        Console.WriteLine("- - - - - - - - - - - - - - - - - - - - - - - - - - -");
        Console.WriteLine("----------------------------------------------------");
        Console.WriteLine("----------------------------------------------------");

        // Часть 3: Цикл do-while
        Console.WriteLine("\n=== Цикл DO-WHILE ===");
        double xDoWhile = -4;
        positivY.Clear();

        do
        {
            double y;
            if (xDoWhile <= 0)
            {
                y = Math.Pow(xDoWhile, 2) - 1;
            }
            else if (xDoWhile > 0 && xDoWhile <= 1.5)
            {
                y = Math.Cos(xDoWhile);
            }
            else
            {
                y = Math.Sin(xDoWhile - 1);
            }
            
            Console.WriteLine($"x = {xDoWhile,6:F1}          y = {y,10:F6}");
            
            if (y > 0)
            {
                positivY.Add(new Point(xDoWhile, y));
            }
            
            xDoWhile += 0.5;
        } while (xDoWhile <= 4);
        
        Console.WriteLine("- - - - - - - - - - - - - - - - - - - - - - - - - - -");
        Console.WriteLine($"Poloshitelnie znachenia funkcii :  {positivY.Count}");
        Console.WriteLine("- - - - - - - - - - - - - - - - - - - - - - - - - - -");
        Console.WriteLine("----------------------------------------------------");
        Console.WriteLine("------------------------GATOVA----------------------");
        Console.WriteLine("----------------------------------------------------");
    }
}