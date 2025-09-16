using system;

class Program
{
    static void Main()
    {
        Console.WriteLine("Ingresse un numero para multiplicar");
        int numero = int.parse(console.readline()!);

        int i = 1;
        do
        {
            Console.WriteLine($"{numero} x {i} = {numero * i}");
            i = i + 1;
        }
        while (i <= 10);
    }
}