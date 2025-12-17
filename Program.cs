namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ulong numero;
            Console.Write("Ingresa un número entero grande positivo: ");
            numero = ulong.Parse(Console.ReadLine());

            Console.WriteLine("Número ingresado: " + numero);
        }
    }
}