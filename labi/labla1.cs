using System;

class labla1
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        
        Console.WriteLine("--------------------------------------");
        
        Console.Write("Zadai x: ");
        double x = Convert.ToDouble(Console.ReadLine());
        
        Console.Write("Zadai y: ");
        double y = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("\n");
        
        double pi = Math.PI;
        double t = Math.Cos(pi / 7) * Math.Pow(Math.Sin(x), 2) / (2.7 * (x - pi));
        
        Console.WriteLine($"~~~~~~~~~~~~~~~~~~~~~~~~ rezyltat = {t}");
        t = Math.Round(t);
        Console.WriteLine($"~~~ rezyltat, ogryglenni do celix = {t}\n");
        
        Console.WriteLine("konicc!!!");
        Console.WriteLine("--------------------------------------");
    }
}
