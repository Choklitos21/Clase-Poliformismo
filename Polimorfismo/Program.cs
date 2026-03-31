using Polimorfismo.Examples;

namespace Polimorfismo
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=================================");
            Console.WriteLine(" DEMOSTRACIÓN DE POLIMORFISMO ");
            Console.WriteLine("=================================\n");

            // Polimorfismo estático
            StaticPolymorphism.Run();

            Console.WriteLine("\n-----------------------------\n");

            // Polimorfismo dinámico
            DynamicPolymorphism.Run();

            Console.WriteLine("\n=============================");
            Console.WriteLine(" FIN DE LA DEMO ");
            Console.WriteLine("=============================");
        }
    }
}