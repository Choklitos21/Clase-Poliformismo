namespace Polimorfismo.Models;

public class Dog: Animal
{
    public override void HacerSonido()
    {
        Console.WriteLine("Guau");
    }
}