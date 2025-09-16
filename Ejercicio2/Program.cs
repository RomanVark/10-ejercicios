using System;

class Program
{
    static void Main()
    {
        Console.Write("Ingresa N (entero positivo): ");  // Pide N.
        int n = int.Parse(Console.ReadLine()!);           // Convierte el texto a int (lanza error si no es número).
        
        int i = 1;                                        // Contador que recorrerá 1..N.
        int suma = 0;                                     // Acumulador.
        
        while (i <= n)                                    // Mientras i no pase de N...
        {
            suma = suma + i;                              // Acumula el i actual.
            i = i + 1;                                    // Incrementa i.
        }

        Console.WriteLine($"Suma = {suma}");              // Muestra resultado.
    }
}
