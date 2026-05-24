using reloj;

internal class Program
{
    static void Main(string[] args)
    {
        Reloj reloj1 = new Reloj(14, 30, 45);
        Reloj reloj2 = new Reloj(9, 5, 2);

        reloj1.MostrarHora();
        reloj2.MostrarHora();

        Console.WriteLine();

    }
}