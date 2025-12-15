using System;

class labla2
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("--------------------------------------");
        
        Console.Write("Zadai x: ");
        double x = Convert.ToDouble(Console.ReadLine());

        Console.Write("Zadai y: ");
        double y = Convert.ToDouble(Console.ReadLine());
        
        Console.WriteLine("\n\n");

        Console.Write("Zadai c: ");
        double c = Convert.ToDouble(Console.ReadLine());

        Console.Write("Zadai d: ");
        double d = Convert.ToDouble(Console.ReadLine());
        
        Console.WriteLine("\n\n");

        double e;
        if (x * y > 3)
        {
            e = Math.Max(x, 3 * Math.Log(Math.Abs(x * y * c * d)));
        }
        else if (x * y >= 0 && x * y <= 3)
        {
            double minXY = Math.Min(x, y);
            double maxCD = Math.Max(c * x, d * y);
            e = 3 * Math.Min(minXY, maxCD);
        }
        else if (x * y < 0)
        {
            e = 2 * c * d - x;
        }
        else
        {
            e = 0; 
        }

        Console.WriteLine($"rezyltat = {e}\n\n");
        Console.WriteLine("zakonchili!!!");
        Console.WriteLine("--------------------------------------");
    }
}