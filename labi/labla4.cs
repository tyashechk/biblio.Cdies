using System;

class labla4
{
    static double Rad;

    static double Perimitir(double Nya)
    {
        double a = 2 * Rad * Math.Sin(Math.PI / Nya);
        double P = Nya * a;
        return P;
    }

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        const int n1 = 10;
        const int n2 = 50;
        const int n3 = 100;
        
        double P1, P2, P3;

        Console.WriteLine("--------------------------------------");
        Console.Write("Zadai radius: ");
        
        if (!double.TryParse(Console.ReadLine(), out Rad))
        {
            Console.WriteLine("Ошибка ввода! Используется значение по умолчанию 1.0");
            Rad = 1.0;
        }
        
        Console.WriteLine();

        P1 = Perimitir(n1);
        Console.WriteLine($"Perimiter ten-ygolnika: {P1:F6}\n");

        P2 = Perimitir(n2);
        Console.WriteLine($"Perimiter pisyat-ygolnika: {P2:F6}\n");

        P3 = Perimitir(n3);
        Console.WriteLine($"Perimiter sto-ygolnika: {P3:F6}\n");

        Console.WriteLine("Vce!!!");
        Console.WriteLine("--------------------------------------");
    }
}