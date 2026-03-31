using Polimorfismo.Models;

namespace Polimorfismo.Examples;

public class DynamicPolymorphism
{
    public static void Run()
    {
        Console.WriteLine("=== Polimorfismo Dinámico (Overriding) ===");

        Animal animal;

        animal = new Dog();
        animal.HacerSonido();

        animal = new Cat();
        animal.HacerSonido();
    }
}



