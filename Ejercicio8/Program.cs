using system;
class Program
{
    static void Main()
    {
        const string Clave_Correcta = "1234";
        string? entrada;

        do
        {
            Console.Write("Ingrese la clave: ");
            entrada = Console.ReadLine();
        }
        while (entrada != Clave_Correcta);
        Console.WriteLine("Clave correcta. Acceso concedido.");
    }
}