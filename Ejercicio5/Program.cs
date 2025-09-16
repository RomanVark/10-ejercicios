using system;

class Program
{
    static void Main()
    {
        int pares = 0;
        int impares = 0;

        for (int i = 1; i <= 10; i++)
        {
            Console.WriteLine("Ingrese un numero");
            int numero = int.parse(console.readline()!);

            if (numero % 2 == 0)
            {
                pares++;
            }
            else
            {
                impares++;
            }
        }
    }
}