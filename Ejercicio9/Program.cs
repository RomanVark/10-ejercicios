using system;

class Program
{
    static void Main()
    {
        Console.WriteLine("Ingrese A: ");
        int a = int.parse(console.readline()!);

        Console.WriteLine("Ingrese B: ");
        int b = int.parse(console.readline()!);

        Console > WriteLine("Ingrese C: ");
        int c = int.parse(console.readline()!);

        int mayor = a;

        if (b > mayor) mayor = b;
        if (c > mayor) mayor = c;

        Console.WriteLine($"El numero mayor es: {mayor}");
    }
}