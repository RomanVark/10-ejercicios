using System;

class Program
{
    static void Main()
    {
        Console.Write("Ingresa un número: ");
        int x = int.Parse(Console.ReadLine()!);

        if (x > 0)
            Console.WriteLine("Positivo");
        else if (x < 0)
            Console.WriteLine("Negativo");
        else
            Console.WriteLine("Cero");
    }
}
