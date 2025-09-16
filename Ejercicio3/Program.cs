using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("------------------------");
        Console.WriteLine("1). Saludar");
        Console.WriteLine("2). Mostar la Fecha");
        Console.WriteLine("3). Salir");
        Console.WriteLine("------------------------");
        Console.WriteLine("Ingrese una opcion.");

        int opcion = int.Parse(Console.ReadLine()!);

        switch (opcion)
        {
            case 1:
                Console.WriteLine("Hola, ¿como estas?");
                break;
            case 2:
                Console.WriteLine(DateTime.Now);
                break;
            case 3:
                Console.WriteLine("Saliendo...");
                break;
            default:
                Console.WriteLine("Opcion incorrecta.");
                break;
        }
    }
}