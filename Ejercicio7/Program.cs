using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Ingrese el numero de calificaciones: ");
        int n = int.Parse(Console.ReadLine()!);

        int i = 1;
        double suma = 0;

        while (i <= n)
        {
            Console.WriteLine($"Calificacion #{i}: ");
            double nota = double.Parse(Console.ReadLine()!);
            suma = suma + nota;
            i + i + 1;
        }

        double promedio = suma / n;
        Console.WriteLine($"El promedio es: {promedio}");
    }
}