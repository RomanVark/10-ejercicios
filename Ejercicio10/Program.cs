using system;

class Program
{
    static void Main()
    {
        Console.WriteLine("Ingrese un numero de dias: ");
        int dias = int.parse(console.readline()!);

        int semanas = dias / 7;
        int diasRestantes = dias % 7;

        Console.WriteLine($"{dias} dias son {semanas} semanas y {diasRestantes} dias");

        if (dias < 0)
        {
            Console.WriteLine("Ingrese un numero positivo");
        }
    }
}